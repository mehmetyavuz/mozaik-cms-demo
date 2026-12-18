<template>
  <footer class="site-footer">
    <div class="wrap">
      <p class="big" v-reveal>{{ siteStore.site.name }}</p>
      <div class="cols" v-reveal.children>
        <div v-if="contact">
          <h6>{{ t('iletisim') }}</h6>
          <p>{{ contact.address }}</p>
          <p><a :href="'mailto:' + contact.email">{{ contact.email }}</a></p>
          <p><a :href="'tel:' + contact.phone1">{{ contact.phone1 }}</a></p>
        </div>
        <div v-if="socials.length">
          <h6>{{ t('bizi takip edin') }}</h6>
          <p v-for="s in socials" :key="s.icon">
            <a :href="s.link" target="_blank" rel="noopener"><i :class="'bi bi-' + s.icon"></i> {{ s.label }}</a>
          </p>
        </div>
        <div>
          <h6>{{ siteStore.site.name }}</h6>
          <p><router-link :to="'/' + $i18n.locale">{{ t('ana sayfa') }}</router-link></p>
          <p><router-link :to="'/' + $i18n.locale + '/iletisim'">{{ t('iletisim') }}</router-link></p>
        </div>
      </div>
      <div class="base">
        <span>© {{ year }} {{ siteStore.site.name }}</span>
        <span class="made"><span class="tile"></span>{{ t('altyapi') }}</span>
      </div>
    </div>
  </footer>
</template>

<script setup>
import {computed, onMounted, ref} from "vue";
import {useI18n} from "vue-i18n";
import {useSiteStore} from "@/stores/site";
import {HTTP} from "@/helpers/http-common";

const {t, locale} = useI18n()
const siteStore = useSiteStore()
const year = new Date().getFullYear()

// Alt bilgi, kiracının panelden yönettiği iletişim kaydından beslenir
const contact = ref(null)
const socials = computed(() => {
  if (!contact.value) return []
  return [
    ['linkedin', 'LinkedIn'], ['instagram', 'Instagram'], ['youtube', 'YouTube'], ['facebook', 'Facebook'], ['twitter', 'X']
  ].filter(([key]) => contact.value[key])
      .map(([key, label]) => ({icon: key === 'twitter' ? 'twitter-x' : key, label, link: contact.value[key]}))
})

onMounted(() => {
  HTTP.get('contact-get', {params: {domain: siteStore.site.domain, lang: locale.value}})
      .then(response => {
        if (response.data && typeof response.data === 'object') contact.value = response.data
      })
      .catch(() => {})
})
</script>

<style scoped>
.site-footer { background: var(--ink); color: var(--cream); padding: clamp(3rem, 8vw, 6rem) 0 1.5rem; margin-top: clamp(3rem, 8vw, 6rem); overflow: hidden; }
.big { font-family: var(--display); font-weight: 800; font-size: clamp(3rem, 12vw, 10rem); line-height: .9; letter-spacing: -.04em; margin: 0 0 3rem; color: var(--accent); }
.cols { display: grid; grid-template-columns: repeat(auto-fit, minmax(14rem, 1fr)); gap: 2rem; }
h6 { font-family: var(--body); font-size: .72rem; letter-spacing: .14em; text-transform: uppercase; opacity: .6; margin-bottom: 1rem; }
p { margin: 0 0 .4rem; }
a { color: var(--cream); text-decoration: none; }
a:hover { color: var(--accent); }
.base { display: flex; justify-content: space-between; flex-wrap: wrap; gap: 1rem; margin-top: 3rem; padding-top: 1.25rem; border-top: 1px solid rgba(255, 255, 255, .15); font-size: .85rem; opacity: .8; }
.made { display: inline-flex; align-items: center; gap: .45rem; }
.tile { width: .7rem; height: .7rem; border-radius: 3px; background: var(--lime); }
</style>
