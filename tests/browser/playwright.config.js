const { defineConfig } = require('@playwright/test');
const url = 'http://127.0.0.1:5187';
module.exports = defineConfig({
  workers: 1,
  use: { baseURL: url, channel: process.env.WY_BROWSER || 'chrome' },
  projects: [360,1280].map(width => ({
    name: 'width-' + width, use: {viewport: {width, height: 820}}
  })),
  webServer: {
    command: 'dotnet run --no-build -c Release --project ../../src/Api --no-launch-profile',
    url,
    env: {
      ASPNETCORE_URLS: url, ASPNETCORE_ENVIRONMENT: 'Development',
      ConnectionStrings__Journal: process.env.WY_BROWSER_SQL ||
        'Server=(localdb)\\MSSQLLocalDB;Database=WorkedYesterday_BrowserTests;Integrated Security=True;TrustServerCertificate=True'
    }
  }
});
