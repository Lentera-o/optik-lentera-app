/**
 * OPTIK LENTERA — Cloudflare Pages Worker
 * Route: /unduh?token=<one-time-token>&file=<Google-Drive-file-id>
 * Keeps all normal website assets served by the Pages ASSETS binding.
 */
const QR_GATEWAY = 'https://script.google.com/macros/s/AKfycbyQWJDvT8HPu4isaz7wtNNxD8qrrbDPSSQ5U0IS6MLyUEO1uFuf5sfg-3Yz-U26srNJ/exec';

export default {
  async fetch(request, env) {
    const url = new URL(request.url);
    if (url.pathname !== '/unduh') {
      if (env && env.ASSETS && typeof env.ASSETS.fetch === 'function') {
        return env.ASSETS.fetch(request);
      }
      return new Response('Not Found', { status: 404 });
    }
    if (request.method !== 'GET') {
      return new Response('Method Not Allowed', { status: 405, headers: { 'Allow': 'GET', 'Cache-Control': 'no-store' } });
    }
    const token = (url.searchParams.get('token') || '').trim();
    const file = (url.searchParams.get('file') || '').trim();
    if (!/^[a-fA-F0-9]{32}$/.test(token) || !/^[-\w]{25,}$/.test(file)) {
      return new Response('Tautan unduhan tidak valid.', { status: 400, headers: { 'Content-Type': 'text/plain; charset=utf-8', 'Cache-Control': 'no-store' } });
    }
    try {
      const gatewayUrl = new URL(QR_GATEWAY);
      gatewayUrl.searchParams.set('action', 'downloadData');
      gatewayUrl.searchParams.set('token', token);
      gatewayUrl.searchParams.set('file', file);
      const upstream = await fetch(gatewayUrl.toString(), { method: 'GET', redirect: 'follow', headers: { 'Accept': 'application/json' }, cf: { cacheTtl: 0, cacheEverything: false } });
      if (!upstream.ok) throw new Error('Gateway PDF tidak merespons dengan benar.');
      const result = await upstream.json();
      if (!result || result.ok !== true || typeof result.data !== 'string' || !result.data) {
        return new Response((result && result.message) || 'PDF tidak tersedia atau tautan sudah digunakan.', { status: 410, headers: { 'Content-Type': 'text/plain; charset=utf-8', 'Cache-Control': 'no-store' } });
      }
      const binary = atob(result.data);
      const bytes = new Uint8Array(binary.length);
      for (let i = 0; i < binary.length; i++) bytes[i] = binary.charCodeAt(i);
      const safeName = String(result.name || 'OPTIK-LENTERA.pdf').replace(/[\\/\r\n";]/g, '_').replace(/[^\x20-\x7E]/g, '_').slice(0, 120) || 'OPTIK-LENTERA.pdf';
      return new Response(bytes, { status: 200, headers: {
        'Content-Type': 'application/pdf',
        'Content-Disposition': 'attachment; filename="' + safeName + '"',
        'Content-Length': String(bytes.byteLength),
        'Cache-Control': 'no-store, no-cache, must-revalidate, private',
        'Pragma': 'no-cache',
        'X-Content-Type-Options': 'nosniff'
      }});
    } catch (error) {
      return new Response('Gagal mengunduh PDF. ' + String(error && error.message || error), { status: 502, headers: { 'Content-Type': 'text/plain; charset=utf-8', 'Cache-Control': 'no-store' } });
    }
  }
};
