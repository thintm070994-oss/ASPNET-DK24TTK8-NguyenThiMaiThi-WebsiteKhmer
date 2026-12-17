
(() => {
  // Unobtrusive mặc định không bật Unicode, nên \p{L} của .NET bị hiểu sai.
  // Giữ cùng quy tắc mật khẩu có chữ và số ở cả trình duyệt và server.
  if (window.jQuery?.validator) {
    window.jQuery.validator.addMethod('regex', function (value, element, pattern) {
      if (this.optional(element)) return true;
      const match = new RegExp(pattern, 'u').exec(value);
      return !!match && match.index === 0 && match[0].length === value.length;
    });
  }
  const stack = document.querySelector('#notifications');
  function dismiss(el) { el.classList.add('closing'); setTimeout(() => el.remove(), 150); }
  function schedule(el) { el.querySelector('button')?.addEventListener('click', () => el.remove()); setTimeout(() => dismiss(el), 2000); }
  document.querySelectorAll('.app-notice').forEach(schedule);
  function notify(message, error = false) {
    if (!stack) return;
    const el = document.createElement('div'); el.className = 'app-notice ' + (error ? 'notice-error' : 'notice-success');
    el.setAttribute('role', error ? 'alert' : 'status'); el.textContent = message;
    const close = document.createElement('button'); close.type = 'button'; close.setAttribute('aria-label', 'Đóng thông báo'); close.textContent = '×'; el.append(close);
    stack.append(el); schedule(el);
  }
  const token = () => document.querySelector('input[name="__RequestVerificationToken"]')?.value || '';
  async function post(url, body) {
    const response = await fetch(url, { method:'POST', headers:{'RequestVerificationToken':token(),'Content-Type':'application/x-www-form-urlencoded','X-Requested-With':'XMLHttpRequest'}, body:new URLSearchParams(body) });
    if (response.status === 401 || response.redirected && response.url.includes('/tai-khoan/dang-nhap')) {
      location.href = '/tai-khoan/dang-nhap?returnUrl=' + encodeURIComponent(location.pathname + location.search); return null;
    }
    if (!response.ok) throw new Error('Không thể thực hiện thao tác. Vui lòng thử lại.');
    return response.json();
  }
  document.querySelectorAll('[data-favorite]').forEach(btn => btn.addEventListener('click', async () => {
    btn.disabled = true;
    try {
      const data = await post('/yeu-thich/chuyen-doi', {maLeHoi:btn.dataset.favorite}); if (!data) return;
      btn.classList.toggle('saved', data.daYeuThich); btn.setAttribute('aria-pressed', String(data.daYeuThich));
      btn.textContent = btn.dataset.fullLabel ? (data.daYeuThich ? '♥ Đã yêu thích' : '♡ Lưu yêu thích') : (data.daYeuThich ? '♥' : '♡');
      notify(data.daYeuThich ? 'Đã thêm vào yêu thích.' : 'Đã bỏ yêu thích.');
      if (!data.daYeuThich && document.querySelector('[data-favorites-page]')) {
        btn.closest('.saved-card')?.remove();
        const remaining = document.querySelectorAll('[data-favorites-page] .saved-card').length;
        if (remaining === 0) location.reload();
        else document.querySelector('[data-favorites-count]').textContent = remaining;
      }
    } catch(e) { notify(e.message, true); } finally { btn.disabled = false; }
  }));
  document.querySelectorAll('[data-toggle-url]').forEach(btn => btn.addEventListener('click', async () => {
    btn.disabled = true;
    try {
      const data = await post(btn.dataset.toggleUrl, {id:btn.dataset.id}); if (!data) return;
      btn.textContent = data.value ? btn.dataset.on : btn.dataset.off;
      btn.classList.toggle('status-on', data.value); btn.classList.toggle('status-off', !data.value);
      btn.setAttribute('aria-pressed', String(data.value)); notify('Đã cập nhật lễ hội.');
    } catch(e) { notify(e.message, true); } finally { btn.disabled = false; }
  }));
  document.querySelectorAll('form[data-confirm]').forEach(form => form.addEventListener('submit', e => { if (!window.confirm(form.dataset.confirm)) e.preventDefault(); }));
})();
