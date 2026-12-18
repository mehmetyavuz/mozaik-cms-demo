# Mozaik · Site Paneli

Mozaik çok kiracılı bir içerik yönetim sistemidir. Bu proje, her kiracının (sitenin) kendi
içeriğini yönettiği paneldir: içerikler, menü, slaytlar, kampanyalar, yayınlar, servisler,
sayılar ve genel ayarlar.

- API ile aynı alan adında `/panel/` altından yayınlanır (`vite.config.js` içindeki `base`).
- Oturum, sitenin alan adı + kullanıcı adı + şifre ile açılır. Demo kurulumunda site,
  giriş ekranındaki listeden seçilir.
- Panelin vurgu rengi oturum açılan sitenin `themeColor` değeridir
  (`GET /api/get-template?domain=`); bkz. `src/helpers/theme.js`.
- Görsel katman `src/assets/mozaik.css` (Bootstrap'in üzerine), hareketler
  `src/helpers/motion.js` (anime.js) içindedir. Bu iki dosya `web/yonetim` ile ortaktır.

## Geliştirme

```
npm install
npm run dev     # http://localhost:8088/panel/ — /api ve /dosya istekleri VITE_DEV_API adresine iletilir
npm run build   # dist/ → API'nin wwwroot/panel/ klasörüne kopyalanır
```

Ortam değişkenleri (hepsi isteğe bağlı): `VITE_API_BASE_URL` (varsayılan `/api`),
`VITE_SOURCE_PATH` (varsayılan `/dosya/`), `VITE_SITE_URL` (varsayılan `/`).
