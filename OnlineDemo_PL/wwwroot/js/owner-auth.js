/* Client-side validation for the owner sign-up / sign-in forms.
   Mirrors the rules and messages from the design; the server (service layer) is still the source of truth. */
(function () {
  'use strict';

  var EMAIL = /^[A-Z0-9.!#$%&'*+/=?^_`{|}~-]+@(?:[A-Z0-9](?:[A-Z0-9-]{0,61}[A-Z0-9])?\.)+[A-Z]{2,63}$/i;
  var PHONE = /^01[0125]\d{8}$/;

  var rules = {
    'name': function (v) { return v.trim() ? null : 'Enter your full name'; },
    'phone': function (v) { return PHONE.test(v.replace(/[\s-]/g, '')) ? null : 'Enter an Egyptian mobile number, for example 01012345678'; },
    'email': function (v) { var value = v.trim(); var local = value.split('@')[0] || ''; return EMAIL.test(value) && local.length <= 64 && !local.includes('..') ? null : 'Enter a valid email address'; },
    'confirm-email': function (v) {
      var email = document.getElementById('f-Email');
      if (!v.trim()) return 'Confirm your email address';
      return email && v.trim().toLowerCase() === email.value.trim().toLowerCase() ? null : 'Email addresses do not match';
    },
    'email-required': function (v) {
      if (!v.trim()) return 'Enter your email address';
      return EMAIL.test(v.trim()) ? null : 'Enter a valid email address';
    },
    'new-password': function (v) { return v.length >= 8 ? null : 'Use at least 8 characters'; },
    'password-required': function (v) { return v ? null : 'Enter your password'; },
    'store-name': function (v) { return v.trim() ? null : 'Enter your store name'; },
    'slug': function (v) { return /^[a-z0-9-]{3,63}$/.test(v.trim().toLowerCase()) ? null : 'Use at least 3 letters, numbers or hyphens'; },
    'choose-category': function (v) { return v ? null : 'Choose a category'; },
    'choose-city': function (v) { return v ? null : 'Choose a city'; },
    'optional-phone': function (v) {
      return !v.trim() || PHONE.test(v.replace(/[\s-]/g, '')) ? null : 'Enter an Egyptian mobile number, for example 01012345678';
    },
    'optional-email': function (v) { return !v.trim() || EMAIL.test(v.trim()) ? null : 'Enter a valid email address'; },
    'current-password': function (v) { return v ? null : 'Enter your current password'; },
    'agree': function (_v, el) { return el.checked ? null : 'Agree to the Terms and Privacy Notice to continue'; }
  };

  function holder(input) {
    return input.type === 'checkbox' ? input.closest('.check') : input.closest('.field');
  }

  // The error paragraph sits inside the field, or right after the checkbox label.
  function errorFor(input) {
    var box = holder(input);
    if (!box) return null;
    if (input.type === 'checkbox') {
      var next = box.nextElementSibling;
      return next && next.classList.contains('err') ? next : null;
    }
    return box.querySelector('.err');
  }

  function clearError(input) {
    var box = holder(input);
    if (!box) return;
    box.classList.remove('invalid');
    input.removeAttribute('aria-invalid');
    input.removeAttribute('aria-describedby');
    var old = errorFor(input);
    if (old) old.remove();
  }

  function showError(input, message) {
    clearError(input);
    var box = holder(input);
    if (!box) return;
    var p = document.createElement('p');
    p.className = 'err';
    p.id = input.id + '-err';
    p.textContent = message;
    box.classList.add('invalid');
    input.setAttribute('aria-invalid', 'true');
    input.setAttribute('aria-describedby', p.id);
    if (input.type === 'checkbox') {
      p.style.marginTop = '6px';
      box.insertAdjacentElement('afterend', p);
    } else {
      box.appendChild(p);
    }
  }

  function check(input) {
    var rule = rules[input.getAttribute('data-rule')];
    if (!rule) return true;
    var message = rule(input.value || '', input);
    if (message) { showError(input, message); return false; }
    clearError(input);
    return true;
  }

  document.querySelectorAll('form[data-auth-form]').forEach(function (form) {
    var inputs = Array.prototype.slice.call(form.querySelectorAll('[data-rule]'));

    form.addEventListener('submit', function (event) {
      var firstInvalid = null;
      inputs.forEach(function (input) {
        if (!check(input) && !firstInvalid) firstInvalid = input;
      });
      if (firstInvalid) {
        event.preventDefault();
        firstInvalid.focus();
      }
    });

    inputs.forEach(function (input) {
      var evt = input.type === 'checkbox' ? 'change' : 'input';
      input.addEventListener(evt, function () {
        if (holder(input).classList.contains('invalid')) check(input);
      });
    });
  });

  document.querySelectorAll('[data-image-input]').forEach(function (input) {
    input.addEventListener('change', function () {
      var file = input.files && input.files[0];
      var wrap = document.querySelector('[data-image-preview-wrap]');
      var image = document.querySelector('[data-image-preview]');
      var name = document.querySelector('[data-image-name]');
      if (!file || !wrap || !image) return;
      if (image.dataset.objectUrl) URL.revokeObjectURL(image.dataset.objectUrl);
      var url = URL.createObjectURL(file);
      image.src = url;
      image.dataset.objectUrl = url;
      if (name) name.textContent = file.name;
      wrap.hidden = false;
    });
  });
})();
