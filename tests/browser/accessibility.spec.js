const {test,expect}=require('@playwright/test');
const {default:AxeBuilder}=require('@axe-core/playwright');

async function scan(page, state){
  const {violations} = await new AxeBuilder({page})
    .withTags(['wcag2a','wcag2aa','wcag21a','wcag21aa','wcag22aa']).analyze();
  expect.soft(violations.map(v=>[v.id,v.nodes.map(n=>n.target)]),state).toEqual([]);
}
test.beforeEach(async({page})=>{
  await page.goto('/');
  await expect(page.getByRole('button',{name:/Try the demo/})).toBeEnabled();
});
test.afterEach(async({page})=>{
  await page.getByRole('button',{name:'WorkedYesterday'}).click();
  const erase=page.getByRole('button',{name:'Erase all'});
  await expect(erase).toBeVisible();
  page.once('dialog',dialog=>dialog.accept());
  await erase.click();
  await expect(erase).toHaveCount(0);
});
test('keyboard navigation, report focus and accessibility scans',async({page})=>{
  await scan(page,'home');
  const demo=page.getByRole('button',{name:/Try the demo/});
  await page.keyboard.press('Tab');
  await page.keyboard.press('Tab');
  await page.keyboard.press('Tab');
  await expect(demo).toBeFocused();
  await page.keyboard.press('Enter');
  await expect(page.getByRole('heading',{name:'Home Wi-Fi'})).toBeVisible();
  await scan(page,'demo');
  await page.getByRole('button',{name:'View report'}).press('Enter');
  const preview=page.getByRole('textbox',{name:'Report preview'});
  await expect(preview).toBeVisible();
  await scan(page,'report');
  await expect(preview).toBeFocused();
  await page.keyboard.press('Escape');
  await expect(preview).toHaveCount(0);
  await expect(page.getByRole('button',{name:'View report'})).toBeFocused();
});
test('form labels, safety screen and stopped state',async({page})=>{
  await page.getByRole('button',{name:'+ New case'}).click();
  await scan(page,'new case');
  await page.getByLabel('What stopped working?').fill('Upstairs printer');
  await page.getByRole('button',{name:'Continue'}).click();
  await expect(page.getByText('Is it safe to continue?')).toBeVisible();
  await scan(page,'safety');
  await page.getByRole('button',{name:/unsure/}).click();
  await expect(page.getByRole('alert')).toBeVisible();
  await scan(page,'blocked');
});
