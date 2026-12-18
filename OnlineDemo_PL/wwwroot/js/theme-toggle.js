(function () {
  'use strict';

  var key = 'localy-theme';
  var root = document.documentElement;

  function apply(theme, persist) {
    var dark = theme === 'dark';
    root.dataset.theme = dark ? 'dark' : 'light';
    document.querySelectorAll('[data-theme-toggle]').forEach(function (button) {
      button.setAttribute('aria-pressed', dark ? 'true' : 'false');
      button.innerHTML = dark ? '☀ <span>Light mode</span>' : '☾ <span>Dark mode</span>';
      button.setAttribute('aria-label', dark ? 'Switch to light mode' : 'Switch to dark mode');
    });
    if (persist) {
      try { localStorage.setItem(key, dark ? 'dark' : 'light'); } catch (_) { }
    }
  }

  var saved;
  try { saved = localStorage.getItem(key); } catch (_) { saved = null; }
  var initial = saved || (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light');
  apply(initial, false);

  document.addEventListener('click', function (event) {
    var button = event.target.closest('[data-theme-toggle]');
    if (!button) return;
    apply(root.dataset.theme === 'dark' ? 'light' : 'dark', true);
  });
})();
