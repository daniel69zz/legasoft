// Panel web de administración y KPIs. Consume la API del Gateway con el JWT del usuario (mismo origen, sin CORS).
// Sin librerías externas: la política de contenido del Gateway solo admite recursos propios.
'use strict';

(() => {
  // El sitio entra como un «equipo» propio. Cajeros nunca; el Administrador solo si WEB-ADMIN está autorizado (RF-006).
  const DEVICE_ID = 'WEB-ADMIN';
  const STORAGE_KEY = 'farmacia-admin-sesion';
  const TOAST_MS = 5000;

  const ROLE_LABELS = {
    Administrador: 'Administrador',
    GerenteGeneral: 'Gerente General',
    Contadora: 'Contadora',
    GerenteOperaciones: 'Gerente de Operaciones',
    Cajero: 'Cajero',
    Farmaceutico: 'Farmacéutico',
    Almacen: 'Almacén',
  };
  // Mismos permisos que RolePermissions del dominio: Reportes, auditoría y asistencia.
  const REPORTS = ['Administrador', 'GerenteGeneral', 'Contadora', 'GerenteOperaciones'];
  const AUDIT = ['Administrador', 'GerenteGeneral', 'Contadora'];
  const ATTENDANCE = ['Administrador', 'GerenteGeneral'];
  const ADMIN = ['Administrador'];

  const REPORT_KINDS = [
    ['ventas', 'Ventas del período'],
    ['compras', 'Compras del período'],
    ['inventario', 'Inventario por producto y lote'],
    ['stock-bajo', 'Productos con stock bajo'],
    ['vencimientos', 'Medicamentos próximos a vencer'],
    ['cierre-diario', 'Cierre diario consolidado'],
  ];

  const ICONS = {
    resumen: 'M4 13h4v7H4zM10 8h4v12h-4zM16 4h4v16h-4z',
    cierres: 'M3 7h18v10H3zM12 9.6a2.4 2.4 0 1 1 0 4.8 2.4 2.4 0 1 1 0-4.8M6.5 10v4M17.5 10v4',
    inventario: 'M4 7l8-4 8 4v10l-8 4-8-4zM4 7l8 4 8-4M12 11v10',
    reportes: 'M7 3h7l5 5v13H7zM14 3v5h5M10 13h6M10 17h6',
    facturas: 'M6 3h12v18l-3-2-3 2-3-2-3 2zM9 8h6M9 12h6',
    sucursales: 'M3 21h18M5 21V8l7-4 7 4v13M9 21v-6h6v6',
    asistencia: 'M12 3a9 9 0 1 1 0 18 9 9 0 1 1 0-18M12 7v5l3 2',
    auditoria: 'M12 3l8 3v6c0 4.5-3.4 8.3-8 9-4.6-.7-8-4.5-8-9V6zM9 12l2 2 4-4',
    usuarios: 'M9 11a4 4 0 1 0 0-8 4 4 0 0 0 0 8M2 21v-1a7 7 0 0 1 14 0v1M16 3.5a4 4 0 0 1 0 7.5M22 21v-1a7 7 0 0 0-4-6.3',
  };

  const PAGES = [
    { id: 'resumen', title: 'Resumen', subtitle: 'Indicadores del negocio', roles: REPORTS, render: renderSummary },
    { id: 'cierres', title: 'Cierres de caja', subtitle: 'Diferencias y entregas', roles: REPORTS, render: renderClosures },
    { id: 'inventario', title: 'Alertas de inventario', subtitle: 'Stock bajo y vencimientos', roles: REPORTS, render: renderInventory },
    { id: 'reportes', title: 'Reportes', subtitle: 'Por período, en Excel o PDF', roles: REPORTS, render: renderReports },
    { id: 'facturas', title: 'Facturas', subtitle: 'Facturas simuladas emitidas', roles: REPORTS, render: renderInvoices },
    { id: 'sucursales', title: 'Sucursales', subtitle: 'Puestos y resumen por sucursal', roles: REPORTS, render: renderBranches },
    { id: 'asistencia', title: 'Asistencia', subtitle: 'Ingreso de los cajeros', roles: ATTENDANCE, render: renderAttendance },
    { id: 'auditoria', title: 'Auditoría', subtitle: 'Operaciones críticas', roles: AUDIT, render: renderAudit },
    { id: 'usuarios', title: 'Usuarios y equipos', subtitle: 'Solo lectura', roles: ADMIN, render: renderUsers },
  ];

  const $ = (sel, root = document) => root.querySelector(sel);
  let session = null;
  let current = null;

  // ---------- Utilidades ----------
  const money = new Intl.NumberFormat('es-BO', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  const integer = new Intl.NumberFormat('es-BO');
  const bs = (v) => `Bs ${money.format(Number(v) || 0)}`;
  const signedBs = (v) => `${v > 0 ? '+' : v < 0 ? '−' : ''}Bs ${money.format(Math.abs(Number(v) || 0))}`;
  const esc = (v) => String(v ?? '').replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
  const pad = (n) => String(n).padStart(2, '0');
  const iso = (d) => `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
  const parseDay = (s) => { const [y, m, d] = s.split('-').map(Number); return new Date(y, m - 1, d); };
  const addDays = (d, n) => { const r = new Date(d); r.setDate(r.getDate() + n); return r; };
  const today = () => { const d = new Date(); d.setHours(0, 0, 0, 0); return d; };
  const dayLabel = (s) => parseDay(s).toLocaleDateString('es-BO', { weekday: 'short', day: 'numeric' });
  const dateTime = (s) => (s ? new Date(s).toLocaleString('es-BO', { day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit' }) : '—');
  const time = (s) => (s ? new Date(s).toLocaleTimeString('es-BO', { hour: '2-digit', minute: '2-digit' }) : '—');
  const plural = (n, one, many) => `${integer.format(n)} ${n === 1 ? one : many}`;
  const sales = (n) => plural(n, 'venta', 'ventas');
  const initials = (name) => name.split(/\s+/).filter(Boolean).slice(0, 2).map((p) => p[0].toUpperCase()).join('');
  const qs = (params) => {
    const p = new URLSearchParams();
    Object.entries(params).forEach(([k, v]) => { if (v !== undefined && v !== null && v !== '') p.set(k, v); });
    const s = p.toString();
    return s ? `?${s}` : '';
  };

  // ---------- API ----------
  class ApiError extends Error {
    constructor(status, message) { super(message); this.status = status; }
  }

  async function problem(res) {
    try {
      const body = await res.json();
      return body.detail || body.title || `Error ${res.status}`;
    } catch { return `Error ${res.status}`; }
  }

  async function request(path, options = {}) {
    const headers = { Accept: 'application/json', ...(options.headers || {}) };
    if (session) headers.Authorization = `Bearer ${session.token}`;
    let res;
    try {
      res = await fetch(path, { ...options, headers });
    } catch {
      throw new ApiError(0, 'No hay conexión con el servidor.');
    }
    if (res.status === 401 && session) {
      signOut();
      toast('aviso', 'La sesión expiró', 'Vuelva a iniciar sesión.');
      throw new ApiError(401, 'Sesión expirada.');
    }
    if (res.status === 403) throw new ApiError(403, 'Su rol no tiene acceso a esta información.');
    if (res.status === 429) throw new ApiError(429, 'Demasiadas consultas seguidas. Espere un minuto.');
    if (res.status >= 502 && res.status <= 524) throw new ApiError(res.status, 'El servidor no está disponible en este momento.');
    if (!res.ok) throw new ApiError(res.status, await problem(res));
    return res;
  }

  const get = async (path) => (await request(path)).json();

  async function download(path, fallbackName) {
    const res = await request(path, { headers: { Accept: '*/*' } });
    const disposition = res.headers.get('Content-Disposition') || '';
    const match = /filename\*?=(?:UTF-8'')?"?([^";]+)"?/i.exec(disposition);
    const name = match ? decodeURIComponent(match[1]) : fallbackName;
    const url = URL.createObjectURL(await res.blob());
    const a = document.createElement('a');
    a.href = url;
    a.download = name;
    document.body.appendChild(a);
    a.click();
    a.remove();
    setTimeout(() => URL.revokeObjectURL(url), 2000);
    return name;
  }

  // ---------- Mensajes flotantes (máximo 3; éxito e info se cierran solos) ----------
  const TOAST_ICONS = {
    exito: '<path d="M22 12a10 10 0 1 1-20 0 10 10 0 0 1 20 0zM9 12l2 2 4-4"/>',
    info: '<path d="M22 12a10 10 0 1 1-20 0 10 10 0 0 1 20 0zM12 16v-4M12 8h.01"/>',
    aviso: '<path d="M10.3 4 2.2 18a2 2 0 0 0 1.8 3h16a2 2 0 0 0 1.7-3L13.7 4a2 2 0 0 0-3.4 0zM12 9v4M12 17h.01"/>',
    error: '<path d="M22 12a10 10 0 1 1-20 0 10 10 0 0 1 20 0zM15 9l-6 6M9 9l6 6"/>',
  };

  function toast(tone, title, detail = '') {
    const box = $('#toasts');
    const el = document.createElement('div');
    el.className = `toast ${tone}`;
    el.setAttribute('role', tone === 'error' || tone === 'aviso' ? 'alert' : 'status');
    el.innerHTML = `<svg viewBox="0 0 24 24" aria-hidden="true">${TOAST_ICONS[tone]}</svg>
      <div><strong>${esc(title)}</strong>${detail ? `<p>${esc(detail)}</p>` : ''}</div>
      <button type="button" aria-label="Cerrar">×</button>`;
    el.querySelector('button').addEventListener('click', () => el.remove());
    box.appendChild(el);
    while (box.children.length > 3) box.firstElementChild.remove();
    if (tone === 'exito' || tone === 'info') {
      let timer = setTimeout(() => el.remove(), TOAST_MS);
      el.addEventListener('mouseenter', () => clearTimeout(timer));
      el.addEventListener('mouseleave', () => { timer = setTimeout(() => el.remove(), TOAST_MS); });
    }
  }

  document.addEventListener('keydown', (e) => {
    if (e.key === 'Escape') $('#toasts').lastElementChild?.remove();
  });

  // ---------- Sesión ----------
  function loadSession() {
    try {
      const s = JSON.parse(sessionStorage.getItem(STORAGE_KEY) || 'null');
      if (s && new Date(s.expiresAt) > new Date()) return s;
    } catch { /* sesión ilegible */ }
    sessionStorage.removeItem(STORAGE_KEY);
    return null;
  }

  function signOut() {
    session = null;
    sessionStorage.removeItem(STORAGE_KEY);
    showLogin();
  }

  function showLogin() {
    $('#app').hidden = true;
    $('#login').hidden = false;
    $('#login-form [name=user]').focus();
  }

  $('#login-form').addEventListener('submit', async (e) => {
    e.preventDefault();
    const form = e.currentTarget;
    const error = $('#login-error');
    const button = form.querySelector('button');
    error.textContent = '';
    const userName = form.user.value.trim();
    const password = form.password.value;
    if (!userName || !password) { error.textContent = 'Escriba el usuario y la contraseña.'; return; }
    button.disabled = true;
    try {
      const res = await fetch('/auth/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
        body: JSON.stringify({ userName, password, deviceId: DEVICE_ID }),
      });
      if (!res.ok) {
        error.textContent = res.status === 403
          ? 'Este perfil no puede entrar desde la web (equipo no autorizado).'
          : await problem(res);
        return;
      }
      const login = await res.json();
      if (!pagesFor(login.role).length) {
        error.textContent = 'Su rol trabaja en el puesto; el panel web es para la gerencia, la contadora y operaciones.';
        return;
      }
      session = login;
      sessionStorage.setItem(STORAGE_KEY, JSON.stringify(login));
      form.password.value = '';
      start();
      toast('exito', `Bienvenido, ${login.fullName}`, ROLE_LABELS[login.role] || login.role);
    } catch {
      error.textContent = 'No hay conexión con el servidor.';
    } finally {
      button.disabled = false;
    }
  });

  $('#logout').addEventListener('click', signOut);

  const pagesFor = (role) => PAGES.filter((p) => p.roles.includes(role));

  function start() {
    $('#login').hidden = true;
    $('#app').hidden = false;
    $('#full-name').textContent = session.fullName;
    $('#role').textContent = ROLE_LABELS[session.role] || session.role;
    $('#initials').textContent = initials(session.fullName);
    $('#nav').innerHTML = pagesFor(session.role).map((p) => `
      <a href="#${p.id}" data-page="${p.id}">
        <svg viewBox="0 0 24 24" aria-hidden="true"><path d="${ICONS[p.id]}"/></svg>
        <span><strong>${esc(p.title)}</strong><small>${esc(p.subtitle)}</small></span>
      </a>`).join('');
    route();
  }

  // ---------- Navegación ----------
  function route() {
    if (!session) return;
    const allowed = pagesFor(session.role);
    const id = location.hash.slice(1);
    current = allowed.find((p) => p.id === id) || allowed[0];
    if (`#${current.id}` !== location.hash) history.replaceState(null, '', `#${current.id}`);
    document.querySelectorAll('#nav a').forEach((a) => {
      if (a.dataset.page === current.id) a.setAttribute('aria-current', 'page');
      else a.removeAttribute('aria-current');
    });
    $('#page-title').textContent = current.title;
    $('#page-subtitle').textContent = current.subtitle;
    document.title = `${current.title} · Panel de la farmacia`;
    render();
  }

  async function render() {
    const page = $('#page');
    page.innerHTML = '<div class="skeleton"></div>';
    try {
      await current.render(page);
      $('#updated').textContent = `Actualizado ${new Date().toLocaleTimeString('es-BO', { hour: '2-digit', minute: '2-digit' })}`;
    } catch (err) {
      if (err.status === 401) return;
      page.innerHTML = `<div class="card empty">${esc(err.message)}</div>`;
      toast('error', 'No se pudo cargar la información', err.message);
    }
  }

  window.addEventListener('hashchange', route);
  $('#refresh').addEventListener('click', () => render());

  // ---------- Gráficos SVG ----------
  function niceMax(v) {
    if (v <= 0) return 1;
    const exp = 10 ** Math.floor(Math.log10(v));
    const f = v / exp;
    return (f <= 1 ? 1 : f <= 2 ? 2 : f <= 2.5 ? 2.5 : f <= 5 ? 5 : 10) * exp;
  }

  // Barra con esquinas superiores de 4 px y base recta sobre el eje.
  function barPath(x, y, w, h) {
    if (h <= 0) return '';
    const r = Math.min(4, w / 2, h);
    return `M${x},${y + h}V${y + r}Q${x},${y} ${x + r},${y}H${x + w - r}Q${x + w},${y} ${x + w},${y + r}V${y + h}Z`;
  }

  /** Columnas de una sola serie (ventas por período). Etiqueta directa solo en el máximo y el último. */
  function columnChart(data, { format = bs, aria = '' } = {}) {
    const W = 640, H = 240, left = 56, right = 12, top = 18, bottom = 28;
    const plotW = W - left - right, plotH = H - top - bottom;
    const max = niceMax(Math.max(0, ...data.map((d) => d.value)));
    const band = plotW / Math.max(1, data.length);
    const barW = Math.min(44, band - 2 - band * 0.3);
    const maxIndex = data.reduce((best, d, i) => (d.value > data[best].value ? i : best), 0);
    const ticks = [0, 0.25, 0.5, 0.75, 1].map((t) => t * max);
    const y = (v) => top + plotH - (v / max) * plotH;
    const grid = ticks.map((t) => `<line x1="${left}" x2="${W - right}" y1="${y(t)}" y2="${y(t)}"/>`).join('');
    const tickText = (t) => (max >= 4 ? integer.format(Math.round(t)) : money.format(t));
    const axis = ticks.map((t) => `<text x="${left - 8}" y="${y(t) + 4}" text-anchor="end">${esc(tickText(t))}</text>`).join('');
    const bars = data.map((d, i) => {
      const x = left + i * band + (band - barW) / 2;
      const yy = y(d.value);
      const tip = `${d.label}|${format(d.value)}${d.detail ? `|${d.detail}` : ''}`;
      const label = (i === maxIndex || i === data.length - 1) && d.value > 0
        ? `<text class="value" x="${x + barW / 2}" y="${yy - 6}" text-anchor="middle">${esc(format(d.value))}</text>` : '';
      return `<rect class="hit" x="${left + i * band}" y="${top}" width="${band}" height="${plotH}" data-tip="${esc(tip)}"/>
        <path class="bar" d="${barPath(x, yy, barW, top + plotH - yy)}"/>${label}
        <text class="label" x="${x + barW / 2}" y="${H - 8}" text-anchor="middle">${esc(d.short || d.label)}</text>`;
    }).join('');
    return `<svg class="chart" viewBox="0 0 ${W} ${H}" role="img" aria-label="${esc(aria)}">
      <g class="grid">${grid}</g><g class="axis">${axis}</g>
      <line class="baseline" x1="${left}" x2="${W - right}" y1="${top + plotH}" y2="${top + plotH}"/>${bars}</svg>`;
  }

  /** Barras horizontales ordenadas (ranking por cajero). */
  function rankingChart(data, { format = bs, aria = '' } = {}) {
    const row = 34, W = 440, labelW = 150, valueW = 92;
    const H = Math.max(row, data.length * row);
    const max = Math.max(1, ...data.map((d) => d.value));
    const barMax = W - labelW - valueW;
    const rows = data.map((d, i) => {
      const yy = i * row + 8;
      const w = Math.max(2, (d.value / max) * barMax);
      const tip = `${d.label}|${format(d.value)}${d.detail ? `|${d.detail}` : ''}`;
      const r = Math.min(4, w / 2);
      return `<rect class="hit" x="0" y="${i * row}" width="${W}" height="${row}" data-tip="${esc(tip)}"/>
        <path class="bar" d="M${labelW},${yy}H${labelW + w - r}Q${labelW + w},${yy} ${labelW + w},${yy + r}V${yy + 18 - r}Q${labelW + w},${yy + 18} ${labelW + w - r},${yy + 18}H${labelW}Z"/>
        <text class="label" x="${labelW - 10}" y="${yy + 13}" text-anchor="end">${esc(d.label.length > 22 ? `${d.label.slice(0, 21)}…` : d.label)}</text>
        <text class="value" x="${labelW + w + 8}" y="${yy + 13}">${esc(format(d.value))}</text>`;
    }).join('');
    return `<svg class="chart" viewBox="0 0 ${W} ${H}" role="img" aria-label="${esc(aria)}">${rows}</svg>`;
  }

  // Tooltip compartido de los gráficos.
  const tooltip = $('#tooltip');
  document.addEventListener('mousemove', (e) => {
    const target = e.target.closest?.('[data-tip]');
    if (!target) { tooltip.hidden = true; return; }
    const [title, value, detail] = target.dataset.tip.split('|');
    tooltip.innerHTML = `${esc(title)}<strong>${esc(value)}</strong>${detail ? esc(detail) : ''}`;
    tooltip.hidden = false;
    const x = Math.min(e.clientX + 14, window.innerWidth - tooltip.offsetWidth - 8);
    tooltip.style.left = `${x}px`;
    tooltip.style.top = `${e.clientY + 14}px`;
  });

  // ---------- Tablas ----------
  function table(columns, rows, { empty = 'Sin datos para mostrar.', footer = null, scroll = false } = {}) {
    if (!rows.length) return `<p class="empty">${esc(empty)}</p>`;
    const head = columns.map((c) => `<th class="${c.num ? 'num' : ''}" scope="col">${esc(c.title)}</th>`).join('');
    const body = rows.map((r) => `<tr>${columns.map((c) => `<td class="${c.num ? 'num' : c.wrap ? 'wrap' : ''}">${c.html ? c.html(r) : esc(c.value(r))}</td>`).join('')}</tr>`).join('');
    const foot = footer ? `<tfoot><tr>${footer.map((f, i) => `<td class="${columns[i]?.num ? 'num' : ''}">${esc(f)}</td>`).join('')}</tr></tfoot>` : '';
    return `<div class="table-wrap${scroll ? ' scroll' : ''}"><table><thead><tr>${head}</tr></thead><tbody>${body}</tbody>${foot}</table></div>`;
  }

  /** ReportTableDto del servidor: columnas, filas y totales ya formateados. */
  function reportTable(report) {
    const numeric = report.columns.map((_, i) => report.rows.length > 0
      && report.rows.every((r) => /^[-−+]?(Bs\s)?[\d.,]+$/.test(String(r[i] ?? '').trim()) || r[i] === ''));
    const columns = report.columns.map((title, i) => ({ title, num: numeric[i], value: (r) => r[i] }));
    const footer = report.totals?.length ? report.totals : null;
    return `${report.notice ? `<p class="notice">${esc(report.notice)}</p>` : ''}
      ${table(columns, report.rows, { empty: 'No hay registros en el período.', footer, scroll: true })}`;
  }

  const diffBadge = (v) => {
    if (v === null || v === undefined) return '<span class="badge">—</span>';
    if (Number(v) === 0) return '<span class="badge">Cuadra</span>';
    return `<span class="badge ${v < 0 ? 'danger' : 'warn'}">${esc(signedBs(v))}</span>`;
  };

  const kpi = (label, value, note = '', tone = '') =>
    `<div class="kpi ${tone}"><span>${esc(label)}</span><strong>${esc(value)}</strong>${note ? `<small>${esc(note)}</small>` : ''}</div>`;

  // ---------- Páginas ----------
  let groupBy = 'dia';

  function periods(group) {
    const t = today();
    if (group === 'semana') {
      const monday = addDays(t, -((t.getDay() + 6) % 7));
      return Array.from({ length: 8 }, (_, i) => iso(addDays(monday, -7 * (7 - i))));
    }
    if (group === 'mes') {
      return Array.from({ length: 6 }, (_, i) => iso(new Date(t.getFullYear(), t.getMonth() - (5 - i), 1)));
    }
    return Array.from({ length: 7 }, (_, i) => iso(addDays(t, i - 6)));
  }

  function periodLabel(day, group) {
    const d = parseDay(day);
    if (group === 'mes') return { label: d.toLocaleDateString('es-BO', { month: 'long', year: 'numeric' }), short: d.toLocaleDateString('es-BO', { month: 'short' }) };
    if (group === 'semana') return { label: `Semana del ${d.toLocaleDateString('es-BO', { day: 'numeric', month: 'long' })}`, short: d.toLocaleDateString('es-BO', { day: 'numeric', month: 'short' }) };
    return { label: d.toLocaleDateString('es-BO', { weekday: 'long', day: 'numeric', month: 'long' }), short: dayLabel(day) };
  }

  async function renderSummary(page) {
    const [dash, closures] = await Promise.all([
      get(`/api/dashboard${qs({ groupBy })}`),
      get('/api/cash/closures'),
    ]);
    const ticket = dash.salesCountToday ? dash.salesToday / dash.salesCountToday : 0;
    const byPeriod = periods(groupBy).map((day) => {
      const rows = dash.salesByCashier.filter((r) => r.day === day);
      const count = rows.reduce((s, r) => s + r.sales, 0);
      return { day, ...periodLabel(day, groupBy), value: rows.reduce((s, r) => s + Number(r.total), 0), detail: sales(count) };
    });
    const cashiers = Object.values(dash.salesByCashier.reduce((acc, r) => {
      const c = acc[r.cashierName] ||= { label: r.cashierName, value: 0, sales: 0 };
      c.value += Number(r.total);
      c.sales += r.sales;
      return acc;
    }, {})).map((c) => ({ ...c, detail: sales(c.sales) })).sort((a, b) => b.value - a.value);
    const rangeText = { dia: 'últimos 7 días', semana: 'últimas 8 semanas', mes: 'últimos 6 meses' }[groupBy];
    const lastClosures = closures.slice(0, 6);

    page.innerHTML = `
      <section class="kpis" aria-label="Indicadores">
        ${kpi('Ventas de hoy', bs(dash.salesToday), sales(dash.salesCountToday), 'good')}
        ${kpi('Ticket promedio de hoy', bs(ticket), 'Monto por venta')}
        ${kpi('Ventas de 7 días', bs(dash.salesLast7Days), `Promedio diario ${bs(dash.salesLast7Days / 7)}`)}
        ${kpi('Productos con stock bajo', integer.format(dash.lowStockProducts), 'Bajo el stock mínimo', dash.lowStockProducts ? 'warn' : '')}
        ${kpi('Lotes por vencer', integer.format(dash.expiringLots), 'Dentro del umbral configurado', dash.expiringLots ? 'warn' : '')}
        ${kpi('Lotes vencidos', integer.format(dash.expiredLots), 'Bloqueados para la venta', dash.expiredLots ? 'danger' : '')}
        ${kpi('Cierres con diferencia', integer.format(dash.closuresWithDifference), 'Con justificación registrada', dash.closuresWithDifference ? 'warn' : '')}
      </section>
      <div class="filters" role="group" aria-label="Agrupar ventas">
        <div class="segmented">
          ${[['dia', 'Día'], ['semana', 'Semana'], ['mes', 'Mes']].map(([k, l]) => `<button type="button" data-group="${k}" aria-pressed="${k === groupBy}">${l}</button>`).join('')}
        </div>
      </div>
      <div class="grid-2">
        <section class="card">
          <header><div><h2>Ventas por ${groupBy === 'dia' ? 'día' : groupBy}</h2><p class="muted">${rangeText} · en bolivianos</p></div></header>
          ${byPeriod.some((d) => d.value > 0) ? columnChart(byPeriod, { aria: `Ventas por ${groupBy}, ${rangeText}` }) : '<p class="empty">Todavía no hay ventas sincronizadas en el período.</p>'}
          <details class="table-view"><summary>Ver como tabla</summary>
            ${table([{ title: 'Período', value: (r) => r.label }, { title: 'Ventas', num: true, value: (r) => r.detail }, { title: 'Total', num: true, value: (r) => bs(r.value) }], byPeriod)}
          </details>
        </section>
        <section class="card">
          <header><div><h2>Ventas por cajero</h2><p class="muted">${rangeText}</p></div></header>
          ${cashiers.length ? rankingChart(cashiers, { aria: `Ventas por cajero, ${rangeText}` }) : '<p class="empty">Todavía no hay ventas en el período.</p>'}
        </section>
      </div>
      <section class="card">
        <header><div><h2>Últimos cierres de caja</h2><p class="muted">Diferencia = contado − esperado</p></div><a href="#cierres">Ver todos</a></header>
        ${table([
          { title: 'Cerrado', value: (r) => dateTime(r.closedAt) },
          { title: 'Puesto', value: (r) => r.deviceId },
          { title: 'Cajero', value: (r) => r.cashierName },
          { title: 'Esperado', num: true, value: (r) => bs(r.expectedAmount) },
          { title: 'Contado', num: true, value: (r) => bs(r.countedAmount) },
          { title: 'Diferencia', num: true, html: (r) => diffBadge(r.difference) },
        ], lastClosures, { empty: 'Todavía no hay cierres de caja.' })}
      </section>`;
    page.querySelectorAll('[data-group]').forEach((b) => b.addEventListener('click', () => {
      groupBy = b.dataset.group;
      render();
    }));
  }

  async function renderClosures(page) {
    const closures = await get('/api/cash/closures');
    const monthStart = new Date(today().getFullYear(), today().getMonth(), 1);
    const month = closures.filter((c) => c.closedAt && new Date(c.closedAt) >= monthStart);
    const withDiff = closures.filter((c) => c.difference && Number(c.difference) !== 0);
    const shortage = month.filter((c) => c.difference < 0).reduce((s, c) => s + Number(c.difference), 0);
    const surplus = month.filter((c) => c.difference > 0).reduce((s, c) => s + Number(c.difference), 0);
    const cashiers = [...new Set(closures.map((c) => c.cashierName))].sort();

    page.innerHTML = `
      <section class="kpis">
        ${kpi('Cierres del mes', integer.format(month.length), `de ${integer.format(closures.length)} recientes`)}
        ${kpi('Con diferencia', integer.format(withDiff.length), 'En los últimos 100 cierres', withDiff.length ? 'warn' : '')}
        ${kpi('Faltantes del mes', signedBs(shortage), 'Suma de diferencias negativas', shortage ? 'danger' : '')}
        ${kpi('Sobrantes del mes', signedBs(surplus), 'Suma de diferencias positivas', surplus ? 'warn' : '')}
      </section>
      <section class="card">
        <header>
          <div><h2>Cierres consolidados</h2><p class="muted">Últimos 100 cierres sincronizados desde los puestos (RF-060)</p></div>
          <div class="filters">
            <label>Cajero <select id="f-cashier"><option value="">Todos</option>${cashiers.map((c) => `<option>${esc(c)}</option>`).join('')}</select></label>
            <label>Mostrar <select id="f-diff"><option value="">Todos</option><option value="1">Solo con diferencia</option></select></label>
          </div>
        </header>
        <div id="closures-table"></div>
      </section>`;

    const draw = () => {
      const cashier = $('#f-cashier').value;
      const onlyDiff = $('#f-diff').value === '1';
      const rows = closures.filter((c) => (!cashier || c.cashierName === cashier) && (!onlyDiff || (c.difference && Number(c.difference) !== 0)));
      $('#closures-table').innerHTML = table([
        { title: 'Cerrado', value: (r) => dateTime(r.closedAt) },
        { title: 'Puesto', value: (r) => r.deviceId },
        { title: 'Sucursal', value: (r) => r.branch || '—' },
        { title: 'Cajero', value: (r) => r.cashierName },
        { title: 'Inicial', num: true, value: (r) => bs(r.openingAmount) },
        { title: 'Ventas', num: true, value: (r) => bs(r.salesTotal) },
        { title: 'Egresos', num: true, value: (r) => bs(r.expensesTotal) },
        { title: 'Esperado', num: true, value: (r) => bs(r.expectedAmount) },
        { title: 'Contado', num: true, value: (r) => bs(r.countedAmount) },
        { title: 'Diferencia', num: true, html: (r) => diffBadge(r.difference) },
        { title: 'Justificación', wrap: true, value: (r) => r.justification || '—' },
        { title: 'Entrega', value: (r) => (r.handoverTo ? `${r.handoverTo}${r.handoverConfirmedAt ? ' · confirmada' : ' · pendiente'}` : '—') },
      ], rows, { empty: 'No hay cierres con esos filtros.', scroll: true });
    };
    $('#f-cashier').addEventListener('change', draw);
    $('#f-diff').addEventListener('change', draw);
    draw();
  }

  async function renderInventory(page) {
    const [low, expiring] = await Promise.all([
      get('/api/reports/operations/stock-bajo'),
      get('/api/reports/operations/vencimientos'),
    ]);
    page.innerHTML = `
      <section class="kpis">
        ${kpi('Productos con stock bajo', integer.format(low.rows.length), 'Reponer con una compra', low.rows.length ? 'warn' : '')}
        ${kpi('Lotes por vencer o vencidos', integer.format(expiring.rows.length), expiring.subtitle || '', expiring.rows.length ? 'warn' : '')}
      </section>
      <div class="grid-2 even">
        <section class="card"><header><div><h2>${esc(low.title)}</h2><p class="muted">${esc(low.subtitle)}</p></div>
          <button type="button" class="secondary" data-export="stock-bajo">Excel</button></header>${reportTable(low)}</section>
        <section class="card"><header><div><h2>${esc(expiring.title)}</h2><p class="muted">${esc(expiring.subtitle)}</p></div>
          <button type="button" class="secondary" data-export="vencimientos">Excel</button></header>${reportTable(expiring)}</section>
      </div>`;
    page.querySelectorAll('[data-export]').forEach((b) => b.addEventListener('click', () => exportReport(b, b.dataset.export, {}, 'xlsx')));
  }

  async function exportReport(button, kind, params, format) {
    button.disabled = true;
    try {
      const name = await download(`/api/reports/operations/${kind}${qs({ ...params, format })}`, `${kind}.${format}`);
      toast('exito', 'Reporte descargado', name);
    } catch (err) {
      if (err.status !== 401) toast('error', 'No se pudo descargar el reporte', err.message);
    } finally {
      button.disabled = false;
    }
  }

  async function branchOptions() {
    try {
      const devices = await get('/api/branches/devices');
      return [...new Set(devices.map((d) => d.branch))].sort();
    } catch { return []; }
  }

  async function renderReports(page) {
    const branches = await branchOptions();
    const t = iso(today());
    page.innerHTML = `
      <section class="card">
        <form class="filters" id="report-form">
          <label>Reporte <select name="kind">${REPORT_KINDS.map(([k, l]) => `<option value="${k}">${esc(l)}</option>`).join('')}</select></label>
          <label>Desde <input type="date" name="from" value="${iso(addDays(today(), -6))}" max="${t}"></label>
          <label>Hasta <input type="date" name="to" value="${t}" max="${t}"></label>
          <label>Sucursal <select name="branch"><option value="">Todas</option>${branches.map((b) => `<option>${esc(b)}</option>`).join('')}</select></label>
          <button class="primary" type="submit">Ver reporte</button>
          <button type="button" data-format="xlsx">Excel</button>
          <button type="button" data-format="pdf">PDF</button>
        </form>
      </section>
      <section class="card" id="report-result"><p class="empty">Elija el reporte y el período.</p></section>`;
    const form = $('#report-form');
    const params = () => ({ from: form.from.value, to: form.to.value, branch: form.branch.value });
    const show = async () => {
      const box = $('#report-result');
      box.innerHTML = '<div class="skeleton"></div>';
      try {
        const report = await get(`/api/reports/operations/${form.kind.value}${qs(params())}`);
        box.innerHTML = `<header><div><h2>${esc(report.title)}</h2><p class="muted">${esc(report.subtitle)}</p></div></header>${reportTable(report)}`;
      } catch (err) {
        box.innerHTML = `<p class="empty">${esc(err.message)}</p>`;
      }
    };
    form.addEventListener('submit', (e) => { e.preventDefault(); show(); });
    form.querySelectorAll('[data-format]').forEach((b) => b.addEventListener('click', () => exportReport(b, form.kind.value, params(), b.dataset.format)));
    await show();
  }

  async function renderInvoices(page) {
    const t = iso(today());
    page.innerHTML = `
      <section class="card">
        <form class="filters" id="invoice-form">
          <label>Desde <input type="date" name="from" value="${iso(addDays(today(), -29))}" max="${t}"></label>
          <label>Hasta <input type="date" name="to" value="${t}" max="${t}"></label>
          <label>Cliente o NIT <input name="search" placeholder="Buscar"></label>
          <button class="primary" type="submit">Buscar</button>
        </form>
      </section>
      <section class="card" id="invoice-result"></section>`;
    const form = $('#invoice-form');
    const show = async () => {
      const box = $('#invoice-result');
      box.innerHTML = '<div class="skeleton"></div>';
      try {
        const rows = await get(`/api/invoices${qs({ from: form.from.value, to: form.to.value, search: form.search.value.trim() })}`);
        const total = rows.reduce((s, r) => s + Number(r.total), 0);
        box.innerHTML = `<header><div><h2>${plural(rows.length, 'factura', 'facturas')} · ${esc(bs(total))}</h2>
          <p class="muted">Documentos sin validez fiscal (RF-101)</p></div></header>
          ${table([
            { title: 'N.º', value: (r) => String(r.number).padStart(6, '0') },
            { title: 'Emitida', value: (r) => dateTime(r.issuedAt) },
            { title: 'Recibo', value: (r) => r.receiptNumber },
            { title: 'Cliente', value: (r) => r.customerName },
            { title: 'NIT/CI', value: (r) => r.customerTaxId },
            { title: 'Emitida por', value: (r) => r.issuedBy },
            { title: 'Total', num: true, value: (r) => bs(r.total) },
            { title: '', html: (r) => `<button type="button" data-invoice="${Number(r.number)}">PDF</button>` },
          ], rows, { empty: 'No hay facturas con esos filtros.', scroll: true })}`;
        box.querySelectorAll('[data-invoice]').forEach((b) => b.addEventListener('click', async () => {
          b.disabled = true;
          try {
            const name = await download(`/api/invoices/${b.dataset.invoice}/pdf`, `factura-${b.dataset.invoice}.pdf`);
            toast('exito', `Factura N.º ${b.dataset.invoice.padStart(6, '0')} descargada`, name);
          } catch (err) {
            if (err.status !== 401) toast('error', 'No se pudo descargar la factura', err.message);
          } finally { b.disabled = false; }
        }));
      } catch (err) {
        box.innerHTML = `<p class="empty">${esc(err.message)}</p>`;
      }
    };
    form.addEventListener('submit', (e) => { e.preventDefault(); show(); });
    await show();
  }

  async function renderBranches(page) {
    const devices = await get('/api/branches/devices');
    const branches = [...new Set(devices.map((d) => d.branch))].sort();
    const t = iso(today());
    page.innerHTML = `
      <div class="grid-2">
        <section class="card">
          <form class="filters" id="branch-form">
            <label>Sucursal <select name="branch">${branches.map((b) => `<option>${esc(b)}</option>`).join('')}</select></label>
            <label>Desde <input type="date" name="from" value="${iso(new Date(today().getFullYear(), today().getMonth(), 1))}" max="${t}"></label>
            <label>Hasta <input type="date" name="to" value="${t}" max="${t}"></label>
            <button class="primary" type="submit">Ver resumen</button>
          </form>
          <div id="branch-result"></div>
        </section>
        <section class="card">
          <header><div><h2>Puestos por sucursal</h2><p class="muted">Se asignan desde el puesto del Administrador (RF-100)</p></div></header>
          ${table([{ title: 'Puesto', value: (r) => r.deviceId }, { title: 'Sucursal', value: (r) => r.branch }], devices, { empty: 'No hay puestos asignados.' })}
        </section>
      </div>`;
    const form = $('#branch-form');
    const show = async () => {
      const box = $('#branch-result');
      if (!form.branch.value) { box.innerHTML = '<p class="empty">No hay sucursales registradas.</p>'; return; }
      box.innerHTML = '<div class="skeleton"></div>';
      try {
        const s = await get(`/api/branches/${encodeURIComponent(form.branch.value)}/summary${qs({ from: form.from.value, to: form.to.value })}`);
        box.innerHTML = `
          <section class="kpis">
            ${kpi('Ventas', bs(s.salesTotal), sales(s.sales), 'good')}
            ${kpi('Turnos de caja', integer.format(s.cashSessions), s.devices.join(', ') || 'Sin puestos')}
          </section>
          <h2>Movimiento neto de stock</h2>
          ${table([
            { title: 'Código', value: (r) => r.productCode },
            { title: 'Producto', value: (r) => r.productName },
            { title: 'Neto', num: true, value: (r) => `${r.netQuantity > 0 ? '+' : ''}${integer.format(r.netQuantity)} u.` },
          ], s.stockMovements, { empty: 'Sin movimientos de stock en el período.', scroll: true })}`;
      } catch (err) {
        box.innerHTML = `<p class="empty">${esc(err.message)}</p>`;
      }
    };
    form.addEventListener('submit', (e) => { e.preventDefault(); show(); });
    await show();
  }

  async function renderAttendance(page) {
    const t = iso(today());
    page.innerHTML = `
      <section class="card">
        <header>
          <div><h2>Primer ingreso del día</h2><p class="muted">Se registra al iniciar sesión un cajero en su puesto (RF-008)</p></div>
          <form class="filters" id="att-form"><label>Día <input type="date" name="day" value="${t}" max="${t}"></label></form>
        </header>
        <div id="att-result"></div>
      </section>`;
    const form = $('#att-form');
    const show = async () => {
      const rows = await get(`/api/attendance${qs({ day: form.day.value })}`);
      $('#att-result').innerHTML = table([
        { title: 'Cajero', value: (r) => r.userName },
        { title: 'Puesto', value: (r) => r.deviceId },
        { title: 'Primer ingreso', value: (r) => time(r.firstLoginAt) },
      ], rows, { empty: 'Ningún cajero inició sesión ese día.' });
    };
    form.day.addEventListener('change', () => show().catch((err) => toast('error', 'No se pudo cargar la asistencia', err.message)));
    await show();
  }

  async function renderAudit(page) {
    const t = iso(today());
    page.innerHTML = `
      <section class="card">
        <form class="filters" id="audit-form">
          <label>Desde <input type="date" name="from" value="${iso(addDays(today(), -6))}" max="${t}"></label>
          <label>Hasta <input type="date" name="to" value="${t}" max="${t}"></label>
          <label>Usuario <input name="user" placeholder="Todos"></label>
          <label>Operación <input name="action" placeholder="Por ejemplo: Anulación"></label>
          <button class="primary" type="submit">Filtrar</button>
        </form>
      </section>
      <section class="card" id="audit-result"></section>`;
    const form = $('#audit-form');
    const show = async () => {
      const box = $('#audit-result');
      box.innerHTML = '<div class="skeleton"></div>';
      try {
        const rows = await get(`/api/audit${qs({ from: form.from.value, to: form.to.value, user: form.user.value.trim(), action: form.action.value.trim() })}`);
        box.innerHTML = `<header><div><h2>${plural(rows.length, 'registro', 'registros')}</h2><p class="muted">La bitácora solo admite altas: no se puede modificar ni borrar (RF-075)</p></div></header>
          ${table([
            { title: 'Fecha', value: (r) => dateTime(r.occurredAt) },
            { title: 'Usuario', value: (r) => r.userName },
            { title: 'Operación', value: (r) => r.action },
            { title: 'Detalle', wrap: true, value: (r) => r.detail },
            { title: 'Puesto', value: (r) => r.deviceId || '—' },
          ], rows, { empty: 'No hay registros con esos filtros.', scroll: true })}`;
      } catch (err) {
        box.innerHTML = `<p class="empty">${esc(err.message)}</p>`;
      }
    };
    form.addEventListener('submit', (e) => { e.preventDefault(); show(); });
    await show();
  }

  async function renderUsers(page) {
    const [users, devices] = await Promise.all([get('/api/users'), get('/api/devices')]);
    page.innerHTML = `
      <div class="grid-2">
        <section class="card">
          <header><div><h2>Usuarios</h2><p class="muted">Se crean y desactivan desde el puesto del Administrador</p></div></header>
          ${table([
            { title: 'Usuario', value: (r) => r.userName },
            { title: 'Nombre', value: (r) => r.fullName },
            { title: 'Rol', value: (r) => ROLE_LABELS[r.role] || r.role },
            { title: 'Estado', html: (r) => (r.isActive ? '<span class="badge">Activo</span>' : '<span class="badge danger">Inactivo</span>') },
          ], users)}
        </section>
        <section class="card">
          <header><div><h2>Equipos autorizados</h2><p class="muted">Cajeros y Administrador solo entran desde estos equipos</p></div></header>
          ${table([
            { title: 'Equipo', value: (r) => r.deviceId },
            { title: 'Descripción', value: (r) => r.description || '—' },
            { title: 'Administrador', value: (r) => (r.allowsAdministrator ? 'Sí' : 'No') },
            { title: 'Estado', html: (r) => (r.isActive ? '<span class="badge">Activo</span>' : '<span class="badge danger">Inactivo</span>') },
          ], devices)}
        </section>
      </div>`;
  }

  // ---------- Arranque ----------
  session = loadSession();
  if (session) start(); else showLogin();
})();
