/* Store link field: builds the link from the store name and checks availability while typing.
   Works on any form marked with data-store-link (onboarding step 1 and Store settings). */
(function () {
  'use strict';

  function slugify(text) {
    return text.toLowerCase()
      .replace(/[^a-z0-9]+/g, '-')
      .replace(/^-+|-+$/g, '')
      .slice(0, 63);
  }

  document.querySelectorAll('form[data-store-link]').forEach(function (form) {
    var nameInput = form.querySelector('[data-name-input]');
    var slugInput = form.querySelector('[data-slug-input]');
    var preview = form.querySelector('[data-slug-preview]');
    var status = form.querySelector('[data-slug-status]');
    var url = form.getAttribute('data-check-url');
    if (!slugInput || !status) return;

    var defaultText = status.textContent;
    var touched = slugInput.value.trim() !== '';   // an existing link is never overwritten by the name
    var timer = null;
    var requestId = 0;

    function setStatus(text, kind) {
      status.textContent = text;
      status.className = kind || '';
    }

    function check() {
      var slug = slugInput.value.trim().toLowerCase();
      if (preview) preview.textContent = slug || 'your-store';
      if (!slug) { setStatus(defaultText, ''); return; }
      if (!/^[a-z0-9-]{3,63}$/.test(slug)) { setStatus('Use at least 3 letters, numbers or hyphens', 'bad'); return; }
      if (!url) return;

      var id = ++requestId;
      clearTimeout(timer);
      timer = setTimeout(function () {
        fetch(url + '?slug=' + encodeURIComponent(slug), { credentials: 'same-origin', headers: { 'Accept': 'application/json' } })
          .then(function (r) { return r.ok ? r.json() : null; })
          .then(function (data) {
            if (id !== requestId || !data) return;   // ignore stale answers
            setStatus(data.message, data.available ? 'ok' : 'bad');
          })
          .catch(function () { /* the server still validates on submit */ });
      }, 300);
    }

    if (nameInput) {
      nameInput.addEventListener('input', function () {
        if (touched) return;
        slugInput.value = slugify(nameInput.value);
        check();
      });
    }

    slugInput.addEventListener('input', function () {
      touched = true;
      slugInput.value = slugInput.value.toLowerCase();
      check();
    });

    if (slugInput.value.trim()) check();
  });
})();
