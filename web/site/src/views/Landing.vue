<template>
  <!-- Platformun karşılama sayfası (yalnızca demo kurulumunda): kiracıları ve yönetim panellerini tanıtır. -->
  <div class="landing">
    <header class="top wrap">
      <a class="wordmark" href="/"><span class="tile"></span>mozaik</a>
      <nav>
        <a href="#siteler">{{ t('landing.nav siteler') }}</a>
        <a href="#nasil">{{ t('landing.nav nasil') }}</a>
        <a href="/api/swagger" target="_blank" rel="noopener">API</a>
        <button type="button" class="lang" :aria-label="t('landing.dil')" @click="switchLocale">{{ other.toUpperCase() }}</button>
        <a class="pill small lime" href="/yonetim/">{{ t('landing.nav yonetim') }}</a>
      </nav>
    </header>

    <section class="hero wrap">
      <div class="copy">
        <span class="badge"><span class="pulse"></span>{{ t('landing.rozet') }}</span>
        <h1 ref="headline" :aria-label="t('landing.h1a') + ' ' + t('landing.h1b')">
          <span class="line" aria-hidden="true"><span v-for="(c, i) in t('landing.h1a')" :key="locale + 'a' + i" class="ch">{{ c === ' ' ? '\u00a0' : c }}</span></span>
          <span class="line hl" aria-hidden="true"><span v-for="(c, i) in t('landing.h1b')" :key="locale + 'b' + i" class="ch">{{ c === ' ' ? '\u00a0' : c }}</span></span>
        </h1>
        <p ref="lead" class="lead">
          {{ t('landing.lead') }}
        </p>
        <div ref="actions" class="actions">
          <a class="pill solid lime" href="#siteler">{{ t('landing.gez') }} <span class="arrow">↓</span></a>
          <a class="pill ghost" href="/panel/">{{ t('landing.panel') }} <span class="arrow">→</span></a>
        </div>
      </div>

      <div ref="mosaic" class="mosaic" aria-hidden="true" :style="{gridTemplateColumns: `repeat(${cols}, 1fr)`}">
        <span v-for="n in cols * rows" :key="n" class="cell" @mouseenter="ripple(n - 1)"></span>
      </div>
    </section>

    <section class="stats wrap" v-reveal.children>
      <div><b ref="statSites">{{ sites.length }}</b><span>{{ t('landing.stat kiraci') }}</span></div>
      <div><b>4</b><span>{{ t('landing.stat sablon') }}</span></div>
      <div><b>1</b><span>{{ t('landing.stat api') }}</span></div>
      <div><b>∞</b><span>{{ t('landing.stat kopya') }}</span></div>
    </section>

    <section id="siteler" class="tenants wrap">
      <div class="head">
        <span class="eyebrow">{{ t('landing.kiracilar') }}</span>
        <h2>{{ t('landing.kiracilar h2') }}</h2>
        <p>{{ t('landing.kiracilar p') }}</p>
      </div>
      <div class="cards" v-reveal.children>
        <article v-for="site in sites" :key="site.domain" class="tenant"
                 :style="{'--c': site.themeColor, '--on': on(site.themeColor)}">
          <div class="art">
            <span class="mono">{{ site.title.charAt(0) }}</span>
            <span v-for="k in 9" :key="k" class="bit"></span>
          </div>
          <div class="info">
            <small>{{ t('landing.sablonu', {name: templateName(site.templateId)}) }} · {{ site.domain }}</small>
            <h3>{{ site.title }}</h3>
            <div class="go">
              <a class="pill small open" :href="tenantUrl(site.domain, '/' + locale)">{{ t('landing.ac') }} <span class="arrow">→</span></a>
              <a class="edit" href="/panel/">{{ t('landing.panelde') }}</a>
            </div>
          </div>
        </article>
      </div>
    </section>

    <section id="nasil" class="how wrap">
      <div class="head">
        <span class="eyebrow">{{ t('landing.nasil') }}</span>
        <h2>{{ t('landing.nasil h2') }}</h2>
      </div>
      <ol v-reveal.children>
        <li>
          <span class="num">01</span>
          <h3>{{ t('landing.a1') }}</h3>
          <p>{{ t('landing.a1 p') }}</p>
          <a href="/yonetim/">{{ t('landing.a1 link') }}</a>
        </li>
        <li>
          <span class="num">02</span>
          <h3>{{ t('landing.a2') }}</h3>
          <p>{{ t('landing.a2 p') }}</p>
          <a href="/panel/">{{ t('landing.a2 link') }}</a>
        </li>
        <li>
          <span class="num">03</span>
          <h3>{{ t('landing.a3') }}</h3>
          <p>{{ t('landing.a3 p') }}</p>
          <a href="/api/swagger" target="_blank" rel="noopener">{{ t('landing.a3 link') }}</a>
        </li>
      </ol>
      <p class="note" v-reveal>
        <span class="badge-demo">DEMO</span>
        <i18n-t keypath="landing.not" tag="span" scope="global">
          <template #user><b>{{ demo.userName }}</b></template>
          <template #password><b>{{ demo.password }}</b></template>
          <template #minutes>{{ demo.idleMinutes }}</template>
        </i18n-t>
      </p>
    </section>

    <footer class="foot wrap">
      <span class="wordmark small"><span class="tile"></span>mozaik</span>
      <span>Vue 3 · ASP.NET Core · SQLite</span>
    </footer>
  </div>
</template>

<script setup>
import {computed, nextTick, onBeforeUnmount, onMounted, ref} from 'vue'
import {useI18n} from 'vue-i18n'
import {otherLocale, saveLocale} from '@/helpers/locale'
import {tenantUrl} from '@/helpers/platform'
import {useHead} from '@vueuse/head'
import {HTTP} from '@/helpers/http-common'
import {onColor} from '@/helpers/theme'
import {animate, stagger, reducedMotion, countUp} from '@/helpers/motion'

const {t, te, locale} = useI18n({useScope: 'global'})

useHead({
  title: computed(() => t('landing.baslik')),
  meta: [{name: 'description', content: computed(() => t('landing.aciklama'))}]
})

// Dil seçimi saklanır; kiracı sitelerine ve panellere aynı dille geçilir.
const other = computed(() => otherLocale(locale.value))
function switchLocale() {
  locale.value = other.value
  saveLocale(locale.value)
  document.documentElement.lang = locale.value
}

// Karşılama sayfası hiçbir kiracıya ait değildir: önceki seçim unutulur.
sessionStorage.removeItem('cms.site')

const sites = ref([])
const templates = ref([])
const demo = ref({userName: 'demo', password: 'demo', idleMinutes: 60})
const on = onColor
// Şablon adları veritabanında Türkçedir; bilinen şablonlar arayüz dilinde gösterilir.
const templateName = (id) => te('sablon.' + id) ? t('sablon.' + id) : (templates.value.find(tpl => tpl.id === id)?.name || id)

// ---------------------------------------------------------------- mozaik
const cols = ref(9)
const rows = 8
const mosaic = ref(null)
const headline = ref(null)
const lead = ref(null)
const actions = ref(null)
const statSites = ref(null)
const palette = ['#c6f24e', '#ff5a3c', '#e11d74', '#0f9d7a', '#e69500', '#f6f1e7']
let timer = null

const cells = () => [...mosaic.value.children]
const grid = () => [cols.value, rows]

function paint() {
  // Karoların çoğu koyu kalır; bir kısmı paletten renk alır.
  cells().forEach(cell => {
    cell.style.background = Math.random() < 0.34 ? palette[Math.floor(Math.random() * palette.length)] : ''
    cell.style.borderRadius = Math.random() < 0.18 ? '50%' : ''
  })
}

function ripple(from) {
  if (reducedMotion()) return
  animate(cells(), {
    scale: [{to: .55, duration: 220}, {to: 1, duration: 700, ease: 'outElastic(1, .5)'}],
    rotate: [{to: 12, duration: 220}, {to: 0, duration: 700}],
    delay: stagger(38, {grid: grid(), from})
  })
}

function intro() {
  if (reducedMotion()) return
  animate(cells(), {
    scale: [0, 1],
    opacity: [0, 1],
    duration: 900,
    delay: stagger(45, {grid: grid(), from: 'center'}),
    ease: 'outElastic(1, .6)'
  })
  animate(headline.value.querySelectorAll('.ch'), {
    translateY: ['110%', '0%'],
    rotate: [12, 0],
    duration: 1100,
    delay: stagger(28, {start: 150}),
    ease: 'outExpo'
  })
  animate([lead.value, actions.value], {opacity: [0, 1], translateY: [24, 0], duration: 900, delay: stagger(140, {start: 900}), ease: 'outExpo'})

  // Arada bir rastgele bir karodan dalga yayılır ve birkaç karo renk değiştirir
  timer = setInterval(() => {
    if (document.hidden) return
    const all = cells()
    for (let i = 0; i < 5; i++) {
      const cell = all[Math.floor(Math.random() * all.length)]
      cell.style.background = Math.random() < 0.5 ? palette[Math.floor(Math.random() * palette.length)] : ''
    }
    ripple(Math.floor(Math.random() * all.length))
  }, 3200)
}

onMounted(async () => {
  cols.value = window.innerWidth < 700 ? 6 : 9
  await nextTick()
  paint()
  intro()

  HTTP.get('sitegetall')
      .then(async response => {
        sites.value = response.data.filter(site => site.status)
        await nextTick()
        if (statSites.value) countUp(statSites.value, sites.value.length)
      })
      .catch(error => console.log('sitegetall', error))
  HTTP.get('templategetall')
      .then(response => {
        templates.value = response.data
      })
      .catch(() => {})
  HTTP.get('demo/status')
      .then(response => {
        if (response.data.enabled) demo.value = response.data
      })
      .catch(() => {})
})

onBeforeUnmount(() => clearInterval(timer))
</script>

<style scoped>
.landing { background: var(--ink); color: var(--cream); min-height: 100vh; overflow: hidden; --accent: var(--lime); --on-accent: var(--ink); }
.landing a { color: var(--cream); }

.top { display: flex; align-items: center; justify-content: space-between; padding-block: 1.25rem; }
.wordmark { display: inline-flex; align-items: center; gap: .55rem; font-family: var(--display); font-weight: 800; font-size: 1.6rem; letter-spacing: -.03em; text-decoration: none; }
.wordmark.small { font-size: 1.1rem; }
.tile { width: 1.1rem; height: 1.1rem; border-radius: 4px; background: var(--lime); transition: transform .5s cubic-bezier(.2, .8, .2, 1); }
.wordmark:hover .tile { transform: rotate(135deg) scale(1.15); }
.top nav { display: flex; align-items: center; gap: 1.5rem; }
.top nav a:not(.pill) { text-decoration: none; opacity: .75; font-weight: 550; }
.top nav a:not(.pill):hover { opacity: 1; color: var(--lime); }
.lang { border: 1.5px solid rgba(255, 255, 255, .35); background: none; color: inherit; border-radius: 999px; padding: .28rem .7rem; font-weight: 700; font-size: .78rem; letter-spacing: .06em; transition: border-color .2s, color .2s; }
.lang:hover, .lang:focus-visible { border-color: var(--lime); color: var(--lime); }
.pill.lime { background: var(--lime); color: var(--ink); border-color: var(--lime); box-shadow: none; }
.pill.solid.lime { box-shadow: 4px 4px 0 var(--cream); }
.pill.solid.lime:hover { box-shadow: 7px 7px 0 var(--cream); background: var(--lime); color: var(--ink); }
.pill.ghost { border-color: rgba(255, 255, 255, .4); color: var(--cream); }
.pill.ghost:hover { background: var(--cream); color: var(--ink); }

.hero { display: grid; grid-template-columns: 1.15fr 1fr; gap: 3rem; align-items: center; padding-block: clamp(2rem, 6vw, 5rem) clamp(3rem, 7vw, 6rem); }
.badge { display: inline-flex; align-items: center; gap: .6rem; border: 1px solid rgba(255, 255, 255, .25); border-radius: 999px; padding: .4rem .9rem; font-size: .85rem; }
.pulse { width: .55rem; height: .55rem; border-radius: 50%; background: var(--lime); box-shadow: 0 0 0 0 var(--lime); animation: pulse 1.8s infinite; }
@keyframes pulse { to { box-shadow: 0 0 0 .7rem transparent; } }
h1 { font-size: clamp(3rem, 8.4vw, 7.5rem); line-height: .95; letter-spacing: -.045em; margin: 1.5rem 0; font-weight: 800; }
.line { display: block; overflow: hidden; padding-bottom: .12em; margin-bottom: -.12em; white-space: nowrap; }
.ch { display: inline-block; transform-origin: bottom left; }
.hl { color: var(--lime); }
.lead { font-size: clamp(1.05rem, 1.7vw, 1.35rem); max-width: 34rem; opacity: .8; line-height: 1.6; }
.actions { display: flex; flex-wrap: wrap; gap: 1rem; margin-top: 2rem; }

.mosaic { display: grid; gap: .5rem; transform: rotate(-6deg) scale(1.08); }
.cell { aspect-ratio: 1; border-radius: 10px; background: var(--ink-2); border: 1px solid rgba(255, 255, 255, .07); transition: background .6s, border-radius .6s; }

.stats { display: grid; grid-template-columns: repeat(auto-fit, minmax(11rem, 1fr)); gap: 1rem; border-block: 1px solid rgba(255, 255, 255, .15); padding-block: 2rem; }
.stats b { display: block; font-family: var(--display); font-weight: 800; font-size: clamp(2.4rem, 5vw, 3.8rem); line-height: 1; color: var(--lime); }
.stats span { font-size: .85rem; letter-spacing: .1em; text-transform: uppercase; opacity: .7; }

.head { max-width: 44rem; margin-bottom: 2.5rem; }
.head h2 { font-size: clamp(2rem, 5vw, 4rem); margin: .8rem 0; }
.head p { opacity: .75; font-size: 1.1rem; }
.eyebrow { color: var(--cream); }

.tenants, .how { padding-block: clamp(3.5rem, 9vw, 7rem); }
.cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(15.5rem, 1fr)); gap: 1.25rem; }
.tenant { background: var(--cream); color: var(--ink); border-radius: 24px; overflow: hidden; transition: transform .45s cubic-bezier(.2, .8, .2, 1), box-shadow .45s; }
.tenant:hover { transform: translateY(-10px) rotate(-1.2deg); box-shadow: 10px 10px 0 var(--c); }
.art { position: relative; aspect-ratio: 4 / 3; background: var(--c); display: grid; grid-template-columns: repeat(3, 1fr); gap: .4rem; padding: .9rem; }
.bit { border-radius: 10px; background: rgba(20, 18, 31, .14); transition: transform .5s cubic-bezier(.2, .8, .2, 1), border-radius .5s, background .5s; }
.tenant:hover .bit:nth-child(odd) { transform: scale(.72) rotate(45deg); background: rgba(255, 255, 255, .35); }
.tenant:hover .bit:nth-child(even) { border-radius: 50%; }
.mono { position: absolute; inset: 0; display: grid; place-items: center; z-index: 1; font-family: var(--display); font-weight: 800; font-size: 6rem; color: var(--on); }
.info { padding: 1.25rem 1.25rem 1.5rem; }
.info small { color: var(--muted); font-size: .75rem; letter-spacing: .08em; text-transform: uppercase; }
.info h3 { font-size: 1.7rem; margin: .35rem 0 1.1rem; }
.go { display: flex; align-items: center; justify-content: space-between; gap: .75rem; }
.landing .tenant a { color: var(--ink); }
.landing .tenant .open { background: var(--ink); color: var(--cream); }
.landing .tenant .open:hover { background: var(--c); color: var(--on); border-color: var(--ink); }
.edit { font-size: .85rem; font-weight: 600; }

ol { list-style: none; padding: 0; margin: 0; display: grid; grid-template-columns: repeat(auto-fit, minmax(16rem, 1fr)); gap: 1.25rem; }
ol li { border: 1px solid rgba(255, 255, 255, .2); border-radius: 24px; padding: 1.75rem; transition: background .35s, color .35s, transform .35s cubic-bezier(.2, .8, .2, 1); }
ol li:hover { background: var(--lime); color: var(--ink); transform: translateY(-6px); }
ol li:hover a { color: var(--ink); }
.num { font-family: var(--display); font-weight: 800; font-size: 3rem; line-height: 1; color: var(--lime); transition: color .35s; }
ol li:hover .num { color: var(--ink); }
ol h3 { font-size: 1.5rem; margin: 1rem 0 .6rem; }
ol p { opacity: .8; }
ol a { font-weight: 650; text-decoration: none; }
.note { margin-top: 2rem; padding: 1.25rem 1.5rem; border-radius: 18px; background: var(--ink-2); line-height: 1.7; }
.badge-demo { background: var(--lime); color: var(--ink); font-weight: 800; font-size: .7rem; letter-spacing: .08em; padding: .15rem .45rem; border-radius: 4px; margin-right: .5rem; }

.foot { display: flex; justify-content: space-between; flex-wrap: wrap; gap: 1rem; padding-block: 2rem; border-top: 1px solid rgba(255, 255, 255, .15); opacity: .8; font-size: .9rem; }

@media (max-width: 900px) {
  .hero { grid-template-columns: 1fr; }
  .mosaic { order: -1; max-height: 14rem; overflow: hidden; transform: rotate(-4deg) scale(1.15); opacity: .9; }
  .top nav a:not(.pill) { display: none; }
}
</style>
