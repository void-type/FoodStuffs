// Regression suite: image upload, pin, delete and carousel behavior on the recipe and grocery item edit pages.
// Run with tests/e2e/run.ps1 (see README.md). Executed by `playwright-cli run-code`, so `page` is a Playwright Page.
async (page) => {
  page.on('dialog', d => d.accept());
  page.setDefaultTimeout(12000);

  const base = new URL(page.url()).origin;
  const stamp = `zz-e2e-${Date.now()}`;
  const out = [];
  const check = (name, ok, detail = '') => {
    out.push(`${ok ? 'PASS' : 'FAIL'} ${name}${detail ? ` -- ${detail}` : ''}`);
    flush();
  };
  // The CLI can return before the script finishes, so results are persisted where the runner can poll them.
  const flush = () => page.evaluate(o => localStorage.setItem('e2eResults', o), out.join('\n')).catch(() => {});
  const nav = 'a.nav-link[href="/meal-plans"]';

  const state = () => page.evaluate(() => {
    const items = [...document.querySelectorAll('.carousel-item')];
    const active = items.findIndex(e => e.classList.contains('active'));
    return {
      count: items.length,
      active,
      pinBtnOnActive: !!items[active]?.querySelector('button[title="Pin image"]'),
      pinBtns: document.querySelectorAll('.carousel-item button[title="Pin image"]').length,
      uploading: /Uploading \d+ image/.test(document.body.textContent || ''),
    };
  });
  // Compare only the keys in `expected`.
  const expectState = async (name, expected) => {
    const actual = await state();
    const bad = Object.keys(expected).filter(key => actual[key] !== expected[key]);
    check(name, bad.length === 0, bad.length ? `expected ${JSON.stringify(expected)} got ${JSON.stringify(actual)}` : '');
  };

  const png = color => page.evaluate(c => {
    const cv = document.createElement('canvas');
    cv.width = 64;
    cv.height = 48;
    const ctx = cv.getContext('2d');
    ctx.fillStyle = c;
    ctx.fillRect(0, 0, 64, 48);
    return cv.toDataURL('image/png').split(',')[1];
  }, color);
  const file = async (name, color) => ({ name, mimeType: 'image/png', buffer: Buffer.from(await png(color), 'base64') });
  // Wait for the expected image count and for the uploading indicator to clear.
  const settle = n => page.waitForFunction(
    c => document.querySelectorAll('.carousel-item').length === c && !/Uploading \d+ image/.test(document.body.textContent || ''),
    n,
    { timeout: 10000 },
  ).catch(() => {});
  const modalShown = () => page.waitForSelector('.modal.show').then(() => true).catch(() => false);
  // Recipes move to the recycle bin without a dialog, so the suite purges its test recipe afterwards.
  const inRecycleBin = id => page.evaluate(
    i => fetch('/api/recipes/deleted').then(r => r.json()).then(j => j.recipes.items.some(x => String(x.id) === String(i))),
    id,
  );
  const purgeRecipe = id => page.evaluate(async (i) => {
    const info = await fetch('/api/app/info').then(r => r.json());
    const response = await fetch(`/api/recipes/${i}/permanent`, {
      method: 'DELETE',
      headers: { [info.antiforgeryTokenHeaderName || 'X-Csrf-Token']: info.antiforgeryToken },
    });
    return response.ok;
  }, id);

  let created = false;
  try {
    await page.goto(`${base}/recipes/new`);
    await page.waitForSelector('#name');
    await page.fill('#name', stamp);
    await page.click('button:has-text("Save")');
    await page.waitForURL(u => /\/recipes\/\d+\//.test(u.toString()) && u.toString().endsWith('/edit'));
    await page.waitForSelector('#upload-file', { state: 'attached' });
    created = true;
    await expectState('no images initially', { count: 0, active: -1 });

    await page.setInputFiles('#upload-file', await file('a.png', '#ff0000'));
    await settle(1);
    await expectState('upload one', { count: 1, active: 0, pinBtnOnActive: true, uploading: false });

    await page.setInputFiles('#upload-file', await file('b.png', '#00ff00'));
    await settle(2);
    await expectState('second upload becomes active', { count: 2, active: 1, uploading: false });

    // Which of two parallel uploads finishes last is a race, so the active slide isn't asserted.
    await page.setInputFiles('#upload-file', [await file('c.png', '#0000ff'), await file('d.png', '#ffff00')]);
    await settle(4);
    await expectState('multi upload', { count: 4, uploading: false });

    await page.setInputFiles('#upload-file', { name: 'x.txt', mimeType: 'text/plain', buffer: Buffer.from('nope') });
    await page.waitForTimeout(800);
    check('non-image shows an error', await page.evaluate(() => /not an image and was skipped/.test(document.body.textContent || '')));
    await expectState('non-image is not added', { count: 4, uploading: false });

    await page.click('.carousel-item.active button[title="Pin image"]');
    await page.waitForTimeout(1200);
    await expectState('pin moves the pinned image first', { count: 4, active: 0, pinBtnOnActive: false, pinBtns: 3 });

    await page.click('.carousel-control-prev');
    await page.waitForTimeout(900);
    await expectState('carousel prev wraps to last', { count: 4, active: 3 });

    await page.click('.carousel-item.active button[title="Delete image"]');
    check('delete asks for confirmation', await modalShown());
    await page.click('.modal.show .btn-primary');
    await settle(3);
    await expectState('delete shows the previous image', { count: 3, active: 2 });

    await page.click('.carousel-control-next');
    await page.waitForTimeout(900);
    await page.click('.carousel-item.active button[title="Delete image"]');
    await modalShown();
    await page.click('.modal.show .btn-primary');
    await settle(2);
    await expectState('deleting the first image stays on the first', { count: 2, active: 0 });

    // The carousel must remember the slide the user moved to, so refreshing the recipe doesn't jump back.
    await page.click('.carousel-control-next');
    await page.waitForTimeout(900);
    await expectState('carousel next moves to the second image', { count: 2, active: 1 });
    await page.fill('#name', `${stamp} saved`);
    await page.click('button:has-text("Save")');
    await page.waitForFunction(() => document.querySelector('#name').value.toLowerCase().endsWith('saved'));
    await page.waitForTimeout(1200);
    await expectState('saving keeps images and the current slide', { count: 2, active: 1 });

    // A failed upload must clear the uploading indicator.
    await page.route('**/api/images**', r => (r.request().method() === 'POST'
      ? r.fulfill({ status: 400, contentType: 'application/problem+json', body: JSON.stringify({ status: 400, title: 'One or more validation errors occurred.', errors: { upload: ['stub failure'] } }) })
      : r.continue()));
    await page.setInputFiles('#upload-file', await file('e.png', '#00ffff'));
    await page.waitForTimeout(1500);
    await page.unroute('**/api/images**');
    await expectState('failed upload clears the indicator and adds nothing', { count: 2, uploading: false });

    // Framework error responses (application/problem+json) must show up as readable messages. The 500 shows the trace ID
    // so a user can report it, and a 500 with no usable body (like one from a proxy) must not leak a parse error.
    const messageText = () => page.evaluate(() => document.querySelector('#message-center')?.textContent || '');
    const failUpload = async (response) => {
      await page.route('**/api/images**', r => (r.request().method() === 'POST' ? r.fulfill(response) : r.continue()));
      await page.setInputFiles('#upload-file', await file('s.png', '#ff00ff'));
      await page.waitForTimeout(1200);
      const text = await messageText();
      await page.unroute('**/api/images**');
      await settle(2);
      return text;
    };
    const problem = (status, body) => ({ status, contentType: 'application/problem+json', body: JSON.stringify({ status, ...body }) });

    const validationText = await failUpload(problem(400, { title: 'One or more validation errors occurred.', errors: { RecipeId: ['The value is not valid.'] }, traceId: 'e2e-trace-400' }));
    check('problem details 400 shows its messages', validationText.includes('The value is not valid.'), validationText.trim());

    const serverText = await failUpload(problem(500, { title: 'An error occurred while processing your request.', traceId: 'e2e-trace-500' }));
    check('problem details 500 shows the title and trace ID', serverText.includes('An error occurred while processing your request.') && serverText.includes('e2e-trace-500'), serverText.trim());

    const emptyText = await failUpload({ status: 500, contentType: 'text/plain', body: '' });
    check('500 without a body shows a generic message', /server encountered an error/i.test(emptyText) && !/JSON/i.test(emptyText), emptyText.trim());
    await expectState('failed uploads add nothing', { count: 2, uploading: false });

    // Real error responses from the server (nothing is saved). An API error always has a ProblemDetails body.
    const realResponse = (path, init, withToken = false) => page.evaluate(async ([p, i, tok]) => {
      const headers = { ...(i.headers || {}) };
      if (tok) {
        const info = await fetch('/api/app/info').then(r => r.json());
        headers[info.antiforgeryTokenHeaderName || 'X-Csrf-Token'] = info.antiforgeryToken;
      }
      const response = await fetch(p, { ...i, headers });
      const body = await response.json().catch(() => null);
      return { status: response.status, type: response.headers.get('content-type') || '', body };
    }, [path, init, withToken]);

    const unknown = await realResponse('/api/e2e-no-such-route', {});
    check('unknown api route: 404 problem details', unknown.status === 404 && unknown.type.includes('application/problem+json') && !!unknown.body?.title && !!unknown.body?.traceId, `${unknown.status} ${unknown.type}`);

    const noToken = await realResponse('/api/categories', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: '{}' });
    check('post without the antiforgery token: 400 that names the token', noToken.status === 400 && noToken.type.includes('application/problem+json') && /security token/i.test(noToken.body?.title || ''), `${noToken.status} ${noToken.body?.title}`);

    const notMultipart = await realResponse('/api/images?recipeId=1', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: '{}' }, true);
    check('upload without multipart: reaches the action, not a 404', notMultipart.status === 400 && notMultipart.type.includes('application/problem+json'), `${notMultipart.status} ${notMultipart.type}`);

    const domainFailure = await realResponse('/api/categories', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ id: 0, name: '', showOnCards: true, color: '' }) }, true);
    check('domain failure: 400 problem details with errors by field', domainFailure.status === 400 && domainFailure.type.includes('application/problem+json') && Array.isArray(domainFailure.body?.errors?.name), `${domainFailure.status} ${JSON.stringify(domainFailure.body?.errors || {})}`);

    const badJson = await realResponse('/api/categories', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: '{bad' }, true);
    check('unreadable body: the error key is the empty key', badJson.status === 400 && JSON.stringify(Object.keys(badJson.body?.errors || {})) === '[""]', `${badJson.status} ${JSON.stringify(badJson.body?.errors || {})}`);

    await page.click(nav);
    await page.waitForURL('**/meal-plans');
    await page.goBack();
    await page.waitForSelector('#upload-file', { state: 'attached' });
    await page.waitForTimeout(1200);
    await expectState('returning to the recipe starts on the first image', { count: 2, active: 0 });
  } catch (err) {
    check('script completed', false, String(err).split('\n')[0]);
    await page.evaluate(() => window.addEventListener('beforeunload', ev => ev.stopImmediatePropagation(), true)).catch(() => {});
  }

  // Delete the test recipe.
  try {
    if (created && /\/recipes\/\d+\//.test(page.url())) {
      const recipeId = page.url().match(/\/recipes\/(\d+)\//)[1];
      await page.click('#overflowMenuButton');
      await page.click('.dropdown-menu .dropdown-item.text-danger');
      await page.waitForURL(u => !/\/recipes\/\d+\//.test(u.toString()));
      check('delete moves the recipe to the recycle bin', await inRecycleBin(recipeId));
      check('test recipe deleted', await purgeRecipe(recipeId));
    } else if (created) {
      check('test recipe deleted', false, `not on the recipe page; delete the recipe named "${stamp}" by hand`);
    }
  } catch (err) {
    check('test recipe deleted', false, `${String(err).split('\n')[0]} (delete the recipe named "${stamp}" by hand)`);
  }

  // Grocery items use the same image manager. Deleting the item removes its images, so no cleanup is left behind.
  const groceryStamp = `${stamp}-item`;
  let groceryItemCreated = false;
  try {
    await page.goto(`${base}/grocery-items/new`);
    await page.waitForSelector('#name');
    check('new grocery item says images can be uploaded after saving', await page.evaluate(() => /upload images after saving/i.test(document.body.textContent || '')));
    await page.fill('#name', groceryStamp);
    await page.click('button:has-text("Save")');
    await page.waitForURL(u => /\/grocery-items\/\d+/.test(u.toString()));
    await page.waitForSelector('#upload-file', { state: 'attached' });
    groceryItemCreated = true;
    const groceryItemId = page.url().match(/\/grocery-items\/(\d+)/)[1];
    await expectState('grocery item: no images initially', { count: 0, active: -1 });

    await page.setInputFiles('#upload-file', await file('g1.png', '#ff0000'));
    await settle(1);
    await page.setInputFiles('#upload-file', await file('g2.png', '#00ff00'));
    await settle(2);
    await expectState('grocery item: second upload becomes active', { count: 2, active: 1, pinBtnOnActive: true, uploading: false });

    await page.click('.carousel-item.active button[title="Pin image"]');
    await page.waitForTimeout(1200);
    await expectState('grocery item: pin moves the pinned image first', { count: 2, active: 0, pinBtnOnActive: false, pinBtns: 1 });

    const imageNames = await page.evaluate(i => fetch(`/api/grocery-items/${i}`).then(r => r.json()).then(j => j.images), groceryItemId);
    check('grocery item: images are saved on the item', imageNames.length === 2, JSON.stringify(imageNames));

    await page.click('.carousel-item.active button[title="Delete image"]');
    check('grocery item: delete asks for confirmation', await modalShown());
    await page.click('.modal.show .btn-primary');
    await settle(1);
    await expectState('grocery item: delete removes the image', { count: 1, uploading: false });

    await page.click('#overflowMenuButton');
    await page.click('.dropdown-menu .dropdown-item.text-danger');
    await modalShown();
    await page.click('.modal.show .btn-primary');
    await page.waitForURL(u => !/\/grocery-items\/\d+/.test(u.toString()));
    // Image responses are cached as immutable, so bypass the browser cache to see what the server has.
    const remaining = await page.evaluate(names => Promise.all(names.map(n => fetch(`/api/images/${n}`, { cache: 'no-store' }).then(r => r.status))), imageNames);
    check('grocery item: deleting the item removes its images', remaining.every(s => s !== 200), JSON.stringify(remaining));
    groceryItemCreated = false;
  } catch (err) {
    check('grocery item script completed', false, String(err).split('\n')[0]);
    await page.evaluate(() => window.addEventListener('beforeunload', ev => ev.stopImmediatePropagation(), true)).catch(() => {});
  }

  if (groceryItemCreated) {
    check('test grocery item deleted', false, `delete the grocery item named "${groceryStamp}" by hand`);
  }

  out.push('DONE');
  await flush();
  return out.join('\n');
}
