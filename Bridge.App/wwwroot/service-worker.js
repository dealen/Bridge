const cacheName = 'bridge-training-v2';
const appShell = [
    './',
    './index.html',
    './manifest.webmanifest',
    './css/app.css',
    './lib/bootstrap/dist/css/bootstrap.min.css',
    './favicon.png',
    './icon-192.png',
    './icon-512.png'
];

self.addEventListener('install', event => {
    event.waitUntil(
        caches.open(cacheName)
            .then(cache => cache.addAll(appShell))
            .then(() => self.skipWaiting())
    );
});

self.addEventListener('activate', event => {
    event.waitUntil(
        caches.keys()
            .then(keys => Promise.all(
                keys
                    .filter(key => key.startsWith('bridge-') && key !== cacheName)
                    .map(key => caches.delete(key))
            ))
            .then(() => self.clients.claim())
    );
});

self.addEventListener('fetch', event => {
    const request = event.request;
    if (request.method !== 'GET') {
        return;
    }

    const url = new URL(request.url);
    if (url.origin !== self.location.origin) {
        return;
    }

    event.respondWith((async () => {
        try {
            const response = await fetch(request);
            if (response.ok) {
                const cache = await caches.open(cacheName);
                await cache.put(request, response.clone());
            }
            return response;
        } catch {
            const cached = await caches.match(request);
            if (cached) {
                return cached;
            }

            if (request.mode === 'navigate') {
                const index = await caches.match('./index.html');
                if (index) {
                    return index;
                }
            }

            return Response.error();
        }
    })());
});
