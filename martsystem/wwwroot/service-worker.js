const CACHE_NAME = 'pos-v1-cache';
const urlsToCache = [
// '/',
'/css/pos.css?p=4',
'/lib/jquery/dist/jquery.min.js',
'/image/default.png',
'/image/logo_1.jpg',
'/image/loading-1.gif'
];

self.addEventListener('install', event => {
event.waitUntil(
caches.open(CACHE_NAME)
.then(cache => {
console.log('Service Worker: Caching Files...');
return cache.addAll(urlsToCache);
})
.then(() => self.skipWaiting())
);
});

self.addEventListener('activate', event => {
event.waitUntil(
caches.keys().then(cacheNames => {
return Promise.all(
cacheNames.map(cache => {
    if (cache !== CACHE_NAME) {
        console.log('Service Worker: Clearing Old Cache...');
        return caches.delete(cache);
    }
})
);
})
);
});

self.addEventListener('fetch', event => {
if (event.request.method !== 'GET') return;

event.respondWith(
fetch(event.request)
.then(response => {
if (!response || response.status !== 200 || response.type !== 'basic') {
    return response;
}

const resClone = response.clone();
caches.open(CACHE_NAME).then(cache => {
    cache.put(event.request, resClone);
});
return response;
})
.catch(() => {
return caches.match(event.request).then(res => {
    return res || caches.match('/image/default.png'); 
});
})
);
});