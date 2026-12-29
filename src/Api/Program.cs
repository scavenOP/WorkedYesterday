using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.RateLimiting;
using Engine;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
var local = builder.Environment.IsDevelopment();
var connection = builder.Configuration.GetConnectionString("Journal") ??
    (local ? @"Server=(localdb)\MSSQLLocalDB;Database=WorkedYesterday_Stage3;Integrated Security=True;TrustServerCertificate=True" :
    throw new InvalidOperationException("Configure ConnectionStrings__Journal."));
builder.Services.AddDbContext<Journal>(o => o.UseSqlServer(connection, sql => sql.EnableRetryOnFailure()));
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-WY-CSRF";
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = local ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
});
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 32768);
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(c =>
        RateLimitPartition.GetFixedWindowLimiter(c.Connection.RemoteIpAddress?.ToString() ?? "local",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 180, Window = TimeSpan.FromMinutes(1) }));
});
var app = builder.Build();
using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<Journal>().Database.EnsureCreatedAsync();
if (!local) app.UseHttpsRedirection();
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers.ContentSecurityPolicy =
        "default-src 'self'; script-src 'self'; object-src 'none'; frame-ancestors 'none'; base-uri 'self'; form-action 'self'";
    ctx.Response.Headers.XContentTypeOptions = "nosniff";
    ctx.Response.Headers["Referrer-Policy"] = "no-referrer";
    await next();
});
var root = local ? Path.GetFullPath("../../web/dist/web/browser", app.Environment.ContentRootPath)
                 : Path.Combine(app.Environment.ContentRootPath, "wwwroot");
if (Directory.Exists(root))
{
    var files = new PhysicalFileProvider(root);
    app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = files });
    app.UseStaticFiles(new StaticFileOptions { FileProvider = files });
}
app.UseRateLimiter();
app.MapGet("/health/live", () => Results.Ok(new { status = "live" }));
app.MapGet("/health/ready", async (Journal db, CancellationToken cancel) =>
{
    try
    {
        await db.Cases.AsNoTracking().AnyAsync(cancel);
        return Results.Ok(new { status = "ready" });
    }
    catch (Exception) when (!cancel.IsCancellationRequested)
    {
        return Results.StatusCode(503);
    }
});
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers.CacheControl = "no-store";
    var request = ctx.Request;
    if (HttpMethods.IsGet(request.Method) && request.Path.StartsWithSegments("/health"))
    {
        await next();
        return;
    }
    var origin = request.Headers.Origin;
    if (request.Headers["X-Journal"] != "1" || request.Headers["Sec-Fetch-Site"] == "cross-site" ||
        (origin.Count > 0 && !string.Equals(origin.ToString(), $"{request.Scheme}://{request.Host}", StringComparison.OrdinalIgnoreCase)))
    { ctx.Response.StatusCode = 403; return; }
    await next();
});
app.MapPost("/api/session", async (HttpContext ctx, Journal db, IAntiforgery csrf) =>
{
    ctx.Response.Headers["X-WY-CSRF"] = csrf.GetAndStoreTokens(ctx).RequestToken;
    var now = DateTimeOffset.UtcNow;
    var key = Owner(ctx);
    if (key == null || !await db.Devices.AnyAsync(d => d.Id == key && d.Expires > now))
    {
        var token = RandomNumberGenerator.GetHexString(64);
        key = Digest(token);
        db.Devices.Add(new Device { Id = key, Expires = now.AddDays(30) });
        ctx.Response.Cookies.Append("wy", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = !local || ctx.Request.IsHttps,
            SameSite = SameSiteMode.Strict,
            Path = "/",
            Expires = now.AddDays(30)
        });
        await db.SaveChangesAsync();
    }
    await db.Devices.Where(x => x.Expires <= now).ExecuteDeleteAsync();
    return Results.Ok(await db.Cases.Where(c => c.Owner == key).OrderByDescending(c => c.Created)
        .Select(c => new { c.Id, c.Name, c.Demo }).ToArrayAsync());
});
app.MapPost("/api/case", async Task<IResult> (Command cmd, HttpContext ctx, Journal db, IAntiforgery csrf) =>
{
    if (!await csrf.IsRequestValidAsync(ctx)) return Results.StatusCode(403);
    var owner = Owner(ctx);
    var now = DateTimeOffset.UtcNow;
    if (owner == null || !await db.Devices.AnyAsync(d => d.Id == owner && d.Expires > now))
        return Results.Unauthorized();
    if (cmd.Op == "erase")
    {
        await db.Devices.Where(x => x.Id == owner).ExecuteDeleteAsync();
        ctx.Response.Cookies.Delete("wy");
        return Results.Ok();
    }
    var mine = db.Cases.Where(c => c.Owner == owner);
    Entry row;
    Timeline t;
    if (cmd.Op is "create" or "demo")
    {
        if (cmd.Id == Guid.Empty) return Results.BadRequest();
        var existing = await mine.SingleOrDefaultAsync(x => x.Id == cmd.Id);
        if (existing != null) return View(existing, existing.Read(), now);
        bool demo = cmd.Op == "demo";
        if (!demo && (string.IsNullOrWhiteSpace(cmd.Name) || cmd.Name.Length > 80 ||
            cmd.Kind is not ("Wi-Fi" or "Printer" or "Other"))) return Results.BadRequest();
        row = new() { Owner = owner, Id = cmd.Id, Demo = demo, Created = now, Name = demo ? "Home Wi-Fi" : cmd.Name.Trim() };
        t = demo ? Timeline.Sample(now) : new Timeline { Kind = cmd.Kind, Intermittent = cmd.Intermittent };
        if (!demo)
        {
            var past = await mine.Where(c => !c.Demo && c.Name == row.Name).ToListAsync();
            t.Learn(past.Select(c => c.Read()));
            if (Timeline.Hazard(row.Name)) t.Screen = "blocked";
        }
        db.Cases.Add(row);
    }
    else
    {
        var found = await mine.SingleOrDefaultAsync(x => x.Id == cmd.Id);
        if (found == null) return Results.NotFound();
        row = found;
        t = row.Read();
        if (cmd.Op == "read") return View(row, t, now);
        if (row.Version != cmd.Version) return Results.Conflict();
        if (cmd.Op == "delete") db.Remove(row);
        else if (!t.Apply(cmd, now, row.Demo)) return Results.Conflict();
    }
    row.Data = JsonSerializer.Serialize(t);
    row.Version++;
    try { await db.SaveChangesAsync(); }
    catch (DbUpdateConcurrencyException) { return Results.Conflict(); }
    return View(row, t, now);
});
app.Run();

static string Digest(string token) => Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(token)));
static string? Owner(HttpContext c) => c.Request.Cookies["wy"] is { Length: 64 } token ? Digest(token) : null;
static IResult View(Entry row, Timeline t, DateTimeOffset now) => Results.Ok(new
{
    row.Id,
    row.Name,
    row.Demo,
    row.Version,
    t.Kind,
    t.Screen,
    t.Checks,
    t.Changes,
    t.Closed,
    t.Declined,
    plan = t.Evaluate(now),
    clock = t.Clock ?? now,
    t.Confirmed
});

class Device
{
    public string Id { get; set; } = "";
    public DateTimeOffset Expires { get; set; }
}
class Entry
{
    public Guid Id { get; set; }
    public string Owner { get; set; } = "";
    public string Name { get; set; } = "";
    public bool Demo { get; set; }
    public DateTimeOffset Created { get; set; }
    public string Data { get; set; } = "";
    public int Version { get; set; }
    public Timeline Read() => JsonSerializer.Deserialize<Timeline>(Data)!;
}
class Journal(DbContextOptions<Journal> options) : DbContext(options)
{
    public DbSet<Entry> Cases => Set<Entry>();
    public DbSet<Device> Devices => Set<Device>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        var e = b.Entity<Entry>();
        e.HasKey(x => new { x.Owner, x.Id });
        e.Property(x => x.Owner).HasMaxLength(64);
        b.Entity<Device>().Property(x => x.Id).HasMaxLength(64);
        e.HasOne<Device>().WithMany().HasForeignKey(x => x.Owner);
        e.Property(x => x.Version).IsConcurrencyToken();
    }
}
public record Command(string Op, Guid Id, int Version = 0, string Name = "", string Kind = "",
    DateTimeOffset? At = null, bool Works = false, int Minutes = 1, bool Reversible = false,
    bool Intermittent = false, int[]? Ids = null, string? Preset = null);
