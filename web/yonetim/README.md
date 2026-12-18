# Mozaik · Platform Yönetimi

Mozaik çok kiracılı bir içerik yönetim sistemidir. Bu proje platform yöneticisinin arayüzüdür:
kiracı sitelerin listelenmesi, yeni site açılması (ad, alan adı, şablon, tema rengi, kullanıcılar),
sitelerin ve kullanıcıların etkinleştirilip devre dışı bırakılması.

- API ile aynı alan adında `/yonetim/` altından yayınlanır (`vite.config.js` içindeki `base`).
- Oturum, alan adı verilmeden `POST /api/login {userName, password}` ile açılır; yalnızca
  platform yöneticileri (rol: Admin) girebilir ve belirteç hiçbir siteye bağlı değildir.
- Görsel katman `src/assets/mozaik.css` (Bootstrap'in üzerine), hareketler
  `src/helpers/motion.js` (anime.js) içindedir. Bu iki dosya `web/panel` ile ortaktır.

## Geliştirme

```
npm install
npm run dev     # http://localhost:8089/yonetim/ — /api istekleri VITE_DEV_API adresine iletilir
npm run build   # dist/ → API'nin wwwroot/yonetim/ klasörüne kopyalanır
```

Ortam değişkeni (isteğe bağlı): `VITE_API_BASE_URL` (varsayılan `/api`).
