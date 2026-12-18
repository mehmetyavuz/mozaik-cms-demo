<template>
  <header class="site-header" :class="{open: drawer}">
    <div class="wrap bar">
      <router-link class="brand" :to="'/' + $i18n.locale" @click="close">
        <span class="monogram">{{ monogram }}</span>
        <span class="name">{{ siteStore.site.name || '…' }}</span>
      </router-link>

      <button class="burger" :aria-expanded="drawer" :aria-label="t('menu')" @click="drawer = !drawer">
        <span></span><span></span>
      </button>

      <nav class="nav" :aria-label="t('menu')">
        <ul class="top">
          <li v-for="(item, index) in menuItems" :key="'m-' + index"
              :class="{has: hasChildren(item), active: openIndex === index}"
              @mouseenter="hover(index)" @mouseleave="hover(-1)">
            <button v-if="hasChildren(item)" class="link" :aria-expanded="openIndex === index"
                    @click="toggle(index)">
              {{ item.title }}<i class="bi bi-chevron-down"></i>
            </button>
            <a v-else class="link" :href="href(item.link)" :target="target(item.link)">{{ item.title }}</a>

            <div v-if="hasChildren(item)" class="panel" :class="{mega: isMega(item)}">
              <template v-if="isMega(item)">
                <div v-for="(group, g) in item.children" :key="'g-' + g" class="group">
                  <h6>{{ group.title }}</h6>
                  <a v-for="(leaf, l) in group.children" :key="'l-' + l"
                     :href="href(leaf.link)" :target="target(leaf.link)">
                    {{ leaf.title }}<i v-if="target(leaf.link)" class="bi bi-arrow-up-right"></i>
                  </a>
                  <a v-if="!hasChildren(group)" :href="href(group.link)">{{ group.title }}</a>
                </div>
              </template>
              <template v-else>
                <a v-for="(leaf, l) in item.children" :key="'l-' + l"
                   :href="href(leaf.link)" :target="target(leaf.link)">{{ leaf.title }}</a>
              </template>
            </div>
          </li>
          <li>
            <router-link class="link" :to="'/' + $i18n.locale + '/iletisim'" @click="close">{{ t('iletisim') }}</router-link>
          </li>
        </ul>

        <form class="search" role="search" @submit.prevent="search">
          <input v-model="queryText" type="search" :placeholder="t('ara')" :aria-label="t('ara')">
          <button type="submit" :disabled="queryText.trim().length < 2" :aria-label="t('ara')">
            <i class="bi bi-search"></i>
          </button>
        </form>

        <a v-if="otherLang" class="lang" :href="'/' + otherLang" @click="saveLocale(otherLang)">{{ otherLang.toUpperCase() }}</a>
      </nav>
    </div>
  </header>
</template>

<script setup>
import {saveLocale} from "@/helpers/locale";
import {computed, ref, watch} from "vue";
import {useI18n} from 'vue-i18n'
import {useRoute, useRouter} from "vue-router";
import {useSiteStore} from "@/stores/site";
import {HTTP} from "@/helpers/http-common";
import {contentHref, isExternal} from "@/helpers/site";
import {animate, stagger, reducedMotion} from "@/helpers/motion";

const {t, locale} = useI18n()
const route = useRoute()
const router = useRouter()
const siteStore = useSiteStore()

const menuItems = ref([])
const otherLang = ref(null)
const drawer = ref(false)
const openIndex = ref(-1)
const queryText = ref('')

const monogram = computed(() => (siteStore.site.name || '·').trim().charAt(0).toLocaleUpperCase('tr-TR'))

const hasChildren = (item) => Array.isArray(item.children) && item.children.length > 0
// Üç seviyeli menü geniş panel olarak, iki seviyeli menü basit liste olarak açılır
const isMega = (item) => item.children.some(hasChildren)
const href = (link) => contentHref(link, locale.value)
const target = (link) => isExternal(link) ? '_blank' : null

const desktop = () => window.matchMedia('(min-width: 992px)').matches
const hover = (index) => {
  if (desktop()) openIndex.value = index
}
const toggle = (index) => {
  openIndex.value = openIndex.value === index ? -1 : index
}
const close = () => {
  drawer.value = false
  openIndex.value = -1
}

// Açılan panelin bağlantıları sırayla belirir
watch(openIndex, (index) => {
  if (index < 0 || reducedMotion()) return
  requestAnimationFrame(() => {
    const links = document.querySelectorAll('.site-header li.active .panel a, .site-header li.active .panel h6')
    if (links.length) animate(links, {opacity: [0, 1], translateY: [10, 0], duration: 450, delay: stagger(22), ease: 'outQuart'})
  })
})

watch(() => route.fullPath, close)

const search = () => {
  const query = queryText.value.trim()
  if (query.length < 2) return
  close()
  router.push({name: 'search', params: {lang: locale.value, query}})
}

// Kiracı yönlendirici tarafından çözüldükten sonra menü yüklenir
watch(() => siteStore.site.domain, (domain) => {
  if (!domain) return

  HTTP.get('get-menu-items', {params: {domain, lang: locale.value}})
      .then(response => {
        menuItems.value = response.data
      })
      .catch(error => console.log('get-menu-items', error))

  // Dil değiştirici yalnızca diğer dilde içerik varsa gösterilir
  const other = locale.value === 'tr' ? 'en' : 'tr'
  HTTP.get('get-menu-items', {params: {domain, lang: other}})
      .then(response => {
        if (response.data.length > 0) otherLang.value = other
      })
      .catch(() => {})
}, {immediate: true})
</script>

<style scoped>
.site-header { position: sticky; top: 0; z-index: 1000; background: color-mix(in srgb, var(--cream) 88%, transparent); backdrop-filter: blur(14px); border-bottom: 1.5px solid var(--ink); }
.bar { display: flex; align-items: center; gap: 1.5rem; min-height: 4.5rem; }

.brand { display: inline-flex; align-items: center; gap: .7rem; text-decoration: none; color: var(--ink); }
.monogram { display: grid; place-items: center; width: 2.6rem; height: 2.6rem; border-radius: 12px; background: var(--accent); color: var(--on-accent); border: 1.5px solid var(--ink); font-family: var(--display); font-weight: 800; font-size: 1.35rem; transition: transform .5s cubic-bezier(.2, .8, .2, 1), border-radius .5s; }
.brand:hover .monogram { transform: rotate(-8deg) scale(1.06); border-radius: 50%; }
.name { font-family: var(--display); font-weight: 800; font-size: 1.25rem; letter-spacing: -.02em; }

.nav { margin-left: auto; display: flex; align-items: center; gap: 1rem; }
.top { display: flex; list-style: none; margin: 0; padding: 0; gap: .25rem; }
.top > li { position: static; }
.link { display: inline-flex; align-items: center; gap: .35rem; padding: .55rem .85rem; border: 0; background: none; border-radius: 999px; color: var(--ink); font-weight: 600; text-decoration: none; cursor: pointer; transition: background .2s, color .2s; }
.link .bi { font-size: .7rem; transition: transform .25s; }
li.active > .link, .link:hover { background: var(--ink); color: var(--cream); }
li.active > .link .bi { transform: rotate(180deg); }

.panel { display: none; position: absolute; top: 100%; background: var(--paper); border: 1.5px solid var(--ink); border-radius: 0 0 var(--radius) var(--radius); box-shadow: 8px 8px 0 var(--accent); padding: 1rem; min-width: 15rem; }
li.active > .panel { display: block; }
.panel.mega { left: 0; right: 0; width: min(1180px, 100% - 2.5rem); margin-inline: auto; padding: 2rem; }
li.active > .panel.mega { display: grid; grid-template-columns: repeat(auto-fit, minmax(12rem, 1fr)); gap: 2rem; }
.panel a { display: flex; align-items: center; gap: .4rem; padding: .45rem .2rem; text-decoration: none; font-weight: 550; border-bottom: 1px solid var(--line); transition: padding .2s, color .2s; }
.panel a:hover { padding-left: .6rem; color: var(--ink); background: var(--accent-soft); }
.panel a .bi { font-size: .7rem; opacity: .6; }
.group h6 { font-size: .72rem; letter-spacing: .14em; text-transform: uppercase; color: var(--muted); margin: 0 0 .6rem; font-family: var(--body); font-weight: 700; }

.search { display: flex; align-items: center; border: 1.5px solid var(--ink); border-radius: 999px; background: var(--paper); overflow: hidden; }
.search input { border: 0; background: none; outline: none; padding: .45rem .2rem .45rem .9rem; width: 7.5rem; transition: width .35s cubic-bezier(.2, .8, .2, 1); }
.search input:focus { width: 12rem; }
.search button { border: 0; background: var(--ink); color: var(--cream); width: 2.4rem; height: 2.4rem; border-radius: 50%; margin: -1px; }
.search button:disabled { opacity: .35; }

.lang { font-weight: 800; font-size: .8rem; text-decoration: none; border: 1.5px solid var(--ink); border-radius: 999px; padding: .35rem .7rem; }
.lang:hover { background: var(--accent); color: var(--on-accent); }

.burger { display: none; margin-left: auto; width: 2.8rem; height: 2.8rem; border-radius: 50%; border: 1.5px solid var(--ink); background: var(--paper); position: relative; }
.burger span { position: absolute; left: 28%; right: 28%; height: 2px; background: var(--ink); transition: transform .3s, top .3s; }
.burger span:first-child { top: 42%; }
.burger span:last-child { top: 58%; }
.open .burger span:first-child { top: 50%; transform: rotate(45deg); }
.open .burger span:last-child { top: 50%; transform: rotate(-45deg); }

@media (max-width: 991px) {
  .burger { display: block; }
  .nav { display: none; position: absolute; top: 100%; left: 0; right: 0; background: var(--paper); border-bottom: 1.5px solid var(--ink); padding: 1rem 1.25rem 1.5rem; flex-direction: column; align-items: stretch; max-height: calc(100vh - 5rem); overflow-y: auto; }
  .open .nav { display: flex; }
  .top { flex-direction: column; }
  .link { width: 100%; justify-content: space-between; font-size: 1.1rem; }
  .panel, .panel.mega { position: static; width: auto; box-shadow: none; border: 0; padding: .25rem .85rem 1rem; }
  li.active > .panel.mega { grid-template-columns: 1fr; gap: 1rem; }
  .search input, .search input:focus { width: 100%; flex: 1; }
}
</style>
