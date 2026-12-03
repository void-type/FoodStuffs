// Regression suite: a failed save highlights the field in error. Uses the real server validation and saves nothing,
// because the requests are invalid.
// Run with tests/e2e/run.ps1 (see README.md). Executed by `playwright-cli run-code`, so `page` is a Playwright Page.
async (page) => {
  page.on('dialog', d => d.accept());
  page.setDefaultTimeout(10000);

  const base = new URL(page.url()).origin;
  const out = [];
  const flush = () => page.evaluate(o => localStorage.setItem('e2eResults', o), out.join('\n')).catch(() => {});
  const log = (name, ok, detail = '') => {
    out.push(`${ok ? 'PASS' : 'FAIL'} ${name}${detail ? ` -- ${detail}` : ''}`);
    flush();
  };
  const getJson = path => page.evaluate(p => fetch(p).then(r => r.json()), path);
  const disarmUnloadPrompt = () =>
    page.evaluate(() => window.addEventListener('beforeunload', ev => ev.stopImmediatePropagation(), true)).catch(() => {});

  // Meal plan: an empty name marks the name input.
  try {
    await page.goto(`${base}/meal-plans/new`);
    await page.waitForSelector('#mealPlanName');
    await page.fill('#mealPlanName', '');
    await page.press('#mealPlanName', 'Enter');
    const marked = await page.waitForSelector('#mealPlanName.is-invalid').then(() => true).catch(() => false);
    log('meal plan: empty name marks the name input', marked);
    log('meal plan: name label points at the input', await page.evaluate(() => document.querySelector('label.form-label[for="mealPlanName"]') !== null));
  } catch (err) {
    log('meal plan: script completed', false, String(err).split('\n')[0]);
  }
  await disarmUnloadPrompt();

  // Recipe: a cleared quantity marks that grocery item's row and quantity input, and no other row.
  try {
    const search = await getJson('/api/recipes?take=60');
    let target = null;
    for (const item of search.results.items) {
      const recipe = await getJson(`/api/recipes/${item.id}`);
      if ((recipe.groceryItems || []).length >= 2) {
        target = { id: item.id, slug: item.slug };
        break;
      }
    }

    if (!target) {
      log('recipe: found a recipe with at least two grocery items', false, 'create one by hand to run this check');
    } else {
      await page.goto(`${base}/recipes/${target.id}/${target.slug}/edit`);
      await page.waitForSelector('#grocery-item-list .accordion-item:nth-child(2)');
      const row = '#grocery-item-list .accordion-item:nth-child(2)';
      await page.click(`${row} .accordion-button`);
      await page.waitForSelector(`${row} .accordion-collapse.show`);
      await page.fill(`${row} input[id$="-quantity"]`, '');
      await page.click('button:has-text("Save")');

      const marked = await page.waitForSelector(`${row} .accordion-button.text-danger`).then(() => true).catch(() => false);
      log('recipe: cleared quantity marks the grocery item row', marked);
      log('recipe: cleared quantity marks the quantity input', await page.evaluate(r => document.querySelector(`${r} input[id$="-quantity"]`)?.classList.contains('is-invalid') === true, row));
      const others = await page.evaluate(r => document.querySelectorAll(`#grocery-item-list .accordion-button.text-danger, #grocery-item-list input.is-invalid[id$="-quantity"]`).length, row);
      log('recipe: only the row in error is marked', others === 2, `${others} marked elements (expected the row header and its input)`);
    }
  } catch (err) {
    log('recipe: script completed', false, String(err).split('\n')[0]);
  }
  await disarmUnloadPrompt();

  out.push('DONE');
  await flush();
  return out.join('\n');
}
