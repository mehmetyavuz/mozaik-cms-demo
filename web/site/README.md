# Mozaik: visitor site

The public site of a tenant. One build serves every tenant: it resolves the
tenant from the host name (or `?site=` on a single-host install), asks the API
for that tenant's template and theme colour, and renders the matching home page.

```bash
npm install
npm run dev          # http://localhost:5173, proxies /api and /dosya to http://localhost:8080
npm run build:demo   # build with the platform landing page at /
```

- `src/helpers/site.js`: tenant resolution
- `src/helpers/theme.js`: derives the CSS palette from the tenant's colour
- `src/helpers/motion.js`: anime.js helpers (`v-reveal`, count-up, rising headlines); honours `prefers-reduced-motion`
- `src/components/templates/`: the four home page templates
- `src/views/Landing.vue`: platform landing page (demo builds only)
