// Regression suite: every list page loads without an error message. Query values the page leaves unset (like a null
// "Unused" filter) must not be sent as text the API can't bind.
// Run with tests/e2e/run.ps1 (see README.md). Executed by `playwright-cli run-code`, so `page` is a Playwright Page.
// Read-only: nothing is created or changed.
async (page) => {
  page.on('dialog', d => d.accept());
  page.setDefaultTimeout(8000);

  const base = new URL(page.url()).origin;
  const out = [];
  const flush = () => page.evaluate(o => localStorage.setItem('e2eResults', o), out.join('\n')).catch(() => {});
  const log = (name, ok, detail = '') => {
    out.push(`${ok ? 'PASS' : 'FAIL'} ${name}${detail ? ` -- ${detail}` : ''}`);
    flush();
  };

  const pages = [
    ['recipes', '/recipes'],
    ['grocery items', '/grocery-items'],
    ['grocery items, filtered', '/grocery-items?isOutOfStock=true&isUnused=false'],
    ['categories', '/categories'],
    ['grocery aisles', '/grocery-aisles'],
    ['grocery stores', '/grocery-stores'],
    ['storage locations', '/storage-locations'],
    ['meal plans', '/meal-plans'],
    ['recycle bin', '/recycle-bin'],
  ];

  for (const [name, path] of pages) {
    try {
      const failures = [];
      const onResponse = r => r.url().includes('/api/') && r.status() >= 400 && failures.push(`${r.status()} ${new URL(r.url()).pathname}${new URL(r.url()).search}`);
      page.on('response', onResponse);

      await page.goto(base + path);
      await page.waitForSelector('h1, .h1, h2', { state: 'attached' });
      await page.waitForTimeout(2000);
      page.off('response', onResponse);

      const errors = await page.evaluate(() => [...document.querySelectorAll('#message-center .alert-danger')].map(e => e.textContent.trim()));
      log(`${name}: no error message`, errors.length === 0, errors.join(' | '));
      log(`${name}: no failed API call`, failures.length === 0, failures.join(' | '));
    } catch (err) {
      log(`${name}: page loaded`, false, String(err).split('\n')[0]);
    }
  }

  out.push('DONE');
  await flush();
  return out.join('\n');
}
