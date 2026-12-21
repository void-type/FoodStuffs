// Applies the app's dark mode setting to server-rendered pages before they paint.
// Keep in sync with src/models/DarkModeHelper.ts.
(function () {
  let useDarkMode = false;

  try {
    const appPreference = localStorage.getItem('enableDarkMode');

    if (appPreference) {
      useDarkMode = appPreference === 'true';
    } else if (window.matchMedia) {
      useDarkMode = window.matchMedia('(prefers-color-scheme: dark)').matches;
    }
  } catch {
    // Storage can be blocked. Fall back to light mode.
  }

  if (useDarkMode) {
    document.documentElement.setAttribute('data-bs-theme', 'dark');
  }
})();
