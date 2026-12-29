// Explicit smoke test for the public deployment. Use a new, empty browser profile.
const { chromium } = require('@playwright/test');
const assert = require('node:assert/strict');
const site = 'https://workedyesterday-scavenop.azurewebsites.net';

async function verify() {
  const browser = await chromium.launch({channel: process.env.WY_BROWSER || 'chrome'});
  try {
    const page = await browser.newPage({viewport: {width: 360, height: 820}});
    page.setDefaultTimeout(60000);
    for (const name of ['live','ready']) {
      const response = await page.request.get(site + '/health/' + name);
      assert.equal(response.status(), 200, name);
      assert.equal((await response.json()).status, name);
      console.log(name, response.status());
    }
    await page.goto(site);
    const button = name => page.getByRole('button', {name,exact:true}).first();
    await button('Try the demo →').click();
    await button('Simulate pause').click();
    await button('Simulate website check').click();
    await page.getByText('Works',{exact:true}).nth(1).waitFor();
    await button('Simulate website check').click();
    await page.getByText('Likely cause: Backup upload started').waitFor();
    await button('View report').click();
    assert.match(await page.getByLabel('Report preview').inputValue(), /SIMULATED DEMO/);
    page.once('dialog', dialog=>dialog.accept());
    await button('Remove demo').click();
    await page.getByRole('heading',{name:'Your cases'}).waitFor();
    console.log('Public demo, report and removal passed');
  } finally {
    await browser.close();
  }
}
verify().catch(error=>{ console.error(error.message); process.exitCode=1; });
