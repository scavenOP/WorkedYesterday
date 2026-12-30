const {test, expect} = require('@playwright/test');
const button = (page,name) => page.getByRole('button',{name,exact:true}).first();
const fits = async page => expect(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth)).toBe(true);

test.beforeEach(async ({page})=>{
  await page.goto('/');
  await expect(button(page,'Try the demo →')).toBeEnabled();
  await fits(page);
});
test.afterEach(async ({context})=>{
  await context.setOffline(false);
  const session = await context.request.post('/api/session',{headers:{'X-Journal':'1'}});
  const result = await context.request.post('/api/case',{
    headers:{'X-Journal':'1','X-WY-CSRF':session.headers()['x-wy-csrf']}, data:{op:'erase',id:'00000000-0000-0000-0000-000000000000'}
  });
  expect(result.ok()).toBeTruthy();
});
test('demo reaches a labelled report in under two minutes',async ({page})=>{
  const start=Date.now();
  await button(page,'Try the demo →').click();
  await button(page,'Simulate pause').click();
  await button(page,'Simulate website check').click();
  await expect(page.getByText('Works',{exact:true})).toHaveCount(2);
  await expect(page.getByText(/Likely cause:/)).toHaveCount(0);
  await button(page,'Simulate website check').click();
  await expect(page.getByText('Likely cause: Backup upload started')).toBeVisible();
  await fits(page);
  await button(page,'View report').click();
  const report=page.getByRole('textbox');
  await expect(report).toHaveValue(/SIMULATED DEMO[\s\S]+Reversed · Backup upload started/);
  await report.fill('Redacted');
  await expect(report).toHaveValue('Redacted');
  expect(Date.now()-start).toBeLessThan(120000);
});
test('manual timeline survives reload and safety stop overrides undo',async ({page})=>{
  await button(page,'+ New case').click();
  await page.getByPlaceholder('e.g. Upstairs Wi-Fi').fill('Manual Wi-Fi');
  for (const name of ['Continue','No risks apply','✓ Works','Backup upload started'])
    await button(page,name).click();
  const permission=page.getByRole('checkbox',{name:/Safe to reverse/});
  await expect(permission).not.toBeChecked();
  await permission.check();
  await button(page,'Save change').click();
  await button(page,'× Broken').click();
  await expect(button(page,'Record reversal')).toBeVisible();
  await fits(page);
  await button(page,'Safety concern · Stop').click();
  await expect(page.getByRole('alert')).toContainText('qualified professional');
  await page.reload();
  await page.getByText('Manual Wi-Fi',{exact:false}).first().click();
  await expect(page.getByRole('alert')).toBeVisible();
  await expect(button(page,'Record reversal')).toHaveCount(0);
});
test('an opt-in reminder respects the delay, cancellation and safety stop', async ({page})=>{
  await button(page,'+ New case').click();
  await page.getByPlaceholder('e.g. Upstairs Wi-Fi').fill('Delayed Wi-Fi');
  for (const name of ['Continue','No risks apply']) await button(page,name).click();
  const when = page.locator('input[type=datetime-local]').first();
  await when.fill('2025-01-01T12:00');
  await button(page,'✓ Works').click();
  await expect(when).toHaveValue('');
  await when.fill('2025-01-01T12:05');
  await button(page,'Backup upload started').click();
  await page.getByRole('checkbox',{name:/Safe to reverse/}).check();
  await page.getByRole('checkbox',{name:/Effects may take/}).check();
  await button(page,'Save change').click();
  await expect(when).toHaveValue('');
  await button(page,'× Broken').click();
  await button(page,'Record reversal').click();
  const arm = button(page,'Remind me in this tab');
  const due = page.getByText(/Your check-in is due/);
  await expect(arm).toBeVisible();
  await page.clock.install();
  await arm.click();
  await button(page,'Cancel reminder').click();
  await page.clock.fastForward('00:10:00');
  await expect(arm).toBeVisible();
  await arm.click();
  await page.clock.fastForward('00:19:00');
  await expect(due).toHaveCount(0);
  await page.clock.fastForward('00:02:00');
  await expect(due).toBeVisible();
  await fits(page);
  await button(page,'Refresh').click();
  await arm.click();
  await button(page,'Safety concern · Stop').click();
  await expect(page.getByRole('alert')).toContainText('qualified professional');
  await page.clock.fastForward('00:31:00');
  await expect(due).toHaveCount(0);
  await expect(arm).toHaveCount(0);
});
test('offline shell excludes private data and reconnects',async ({page,context})=>{
  await button(page,'Try the demo →').click();
  await expect(button(page,'Simulate pause')).toBeVisible();
  await page.evaluate(async()=>{await navigator.serviceWorker.ready});
  await context.setOffline(true);
  await page.reload();
  await expect(page.getByText(/Offline ·/)).toBeVisible();
  await expect(page.getByText('Home Wi-Fi',{exact:false})).toHaveCount(0);
  await expect(button(page,'+ New case')).toBeDisabled();
  const refreshed = page.waitForResponse(r => r.url().endsWith('/api/session') && r.ok());
  await context.setOffline(false);
  expect((await refreshed).fromServiceWorker()).toBe(false);
  await expect(page.getByText('Home Wi-Fi',{exact:false})).toBeVisible();
});
test('reconnection retries a transient session error once', async ({page})=>{
  let calls = 0;
  await page.route('**/api/session', route => ++calls === 1
    ? route.fulfill({status:504}) : route.continue());
  await page.evaluate(() => window.dispatchEvent(new Event('online')));
  await expect.poll(() => calls).toBe(2);
  await expect(button(page,'Try the demo →')).toBeEnabled();
  await page.unroute('**/api/session');
});
test('deletion in another tab clears the open report',async ({page,context})=>{
  await button(page,'Try the demo →').click();
  await button(page,'View report').click();
  await expect(page.getByLabel('Report preview')).toBeVisible();
  const other=await context.newPage();
  await other.goto('/');
  other.once('dialog',dialog=>dialog.accept());
  await button(other,'Erase all').click();
  await expect(button(page,'Reload cases')).toBeVisible();
  await expect(page.getByLabel('Report preview')).toHaveCount(0);
  await expect(page.getByText(/Home Wi-Fi/)).toHaveCount(0);
  await button(page,'Reload cases').click();
  await expect(button(page,'Try the demo →')).toBeEnabled();
});
