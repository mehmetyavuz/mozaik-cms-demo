<template>
  <section class="not-found">
    <div class="wrap">
      <p ref="code" class="code">404</p>
      <h1>{{ t('sayfa bulunamadi') }}</h1>
      <a class="pill solid" :href="home">{{ t('ana sayfaya don') }} <span class="arrow">→</span></a>
    </div>
  </section>
</template>

<script setup>
import {onMounted, ref} from "vue";
import {useI18n} from 'vue-i18n';
import {useHead} from "@vueuse/head";
import {useSiteStore} from "@/stores/site";
import {animate, reducedMotion} from "@/helpers/motion";

const {t, locale} = useI18n()
const siteStore = useSiteStore()

// Kiracı bulunamadıysa platformun köküne, bulunduysa kiracının ana sayfasına döner
const home = siteStore.site.hasOwnProperty('template') ? '/' + locale.value : '/'

useHead({title: t('sayfa bulunamadi') + (siteStore.site.name ? ' | ' + siteStore.site.name : '')})

const code = ref(null)
onMounted(() => {
  if (!reducedMotion()) animate(code.value, {rotate: [-8, 0], scale: [.7, 1], opacity: [0, 1], duration: 1200, ease: 'outElastic(1, .5)'})
})
</script>

<style scoped>
.not-found { padding: clamp(4rem, 12vw, 9rem) 0; text-align: center; }
.code { font-family: var(--display); font-weight: 800; font-size: clamp(7rem, 26vw, 18rem); line-height: .85; letter-spacing: -.06em; color: var(--accent); margin: 0; -webkit-text-stroke: 2px var(--ink); }
h1 { font-size: clamp(1.6rem, 4vw, 2.6rem); margin: 1rem 0 2rem; }
</style>
