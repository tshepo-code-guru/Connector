const CACHE = 'connect-v1';
const STATIC = ['/manifest.json'];

self.addEventListener('install', e =>
    e.waitUntil(caches.open(CACHE).then(c => c.addAll(STATIC))));

self.addEventListener('fetch', e => {
    // Only cache GET requests for static assets; pass everything else through
    if (e.request.method !== 'GET') return;
    const url = new URL(e.request.url);
    if (url.pathname.startsWith('/api/') || url.pathname.startsWith('/Auth/')) return;

    e.respondWith(
        fetch(e.request)
            .then(res => {
                if (res.ok && url.origin === location.origin) {
                    const clone = res.clone();
                    caches.open(CACHE).then(c => c.put(e.request, clone));
                }
                return res;
            })
            .catch(() => caches.match(e.request))
    );
});
