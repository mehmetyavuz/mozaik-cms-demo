<template>
  <section class="section">
    <div class="wrap contact">
      <div class="cards" v-reveal.children>
        <div class="card-x item">
          <span class="eyebrow">{{ t('adres') }}</span>
          <p class="value">{{ items.name }}</p>
          <p>{{ items.address }}</p>
        </div>
        <a class="card-x item" :href="'mailto:' + items.email">
          <span class="eyebrow">{{ t('e-posta') }}</span>
          <p class="value">{{ items.email }}</p>
        </a>
        <a class="card-x item" :href="'tel:' + items.phone1">
          <span class="eyebrow">{{ t('telefon') }}</span>
          <p class="value">{{ items.phone1 }}</p>
          <p v-if="items.phone2">{{ items.phone2 }}</p>
        </a>
      </div>
      <div v-if="items.map" class="map" v-reveal>
        <iframe :src="items.map" :title="t('adres')" loading="lazy" referrerpolicy="no-referrer-when-downgrade"></iframe>
      </div>
    </div>
  </section>
</template>

<script setup>
import {onMounted, ref} from "vue";
import {useI18n} from 'vue-i18n'
import {useHead} from '@vueuse/head'
import {HTTP} from '@/helpers/http-common'
import {useSiteStore} from '@/stores/site'
import {useBreadcrumbStore} from "@/stores/breadcrumb";

const {t, locale} = useI18n()
const siteStore = useSiteStore()

useBreadcrumbStore().title = t('iletisim')
useHead({
  title: t('iletisim') + ' | ' + (siteStore.site.name || ''),
  meta: [{name: 'description', content: t('iletisim')}]
})

const items = ref({})
onMounted(() => {
  HTTP.get('contact-get', {params: {domain: siteStore.site.domain, lang: locale.value}})
      .then(response => {
        if (response.data && typeof response.data === 'object') items.value = response.data
      })
      .catch(error => console.log('contact-get', error))
})
</script>

<style scoped>
.contact { display: grid; grid-template-columns: 1fr 1.3fr; gap: 2rem; align-items: start; }
.cards { display: grid; gap: 1rem; }
.item { padding: 1.5rem; }
.value { font-family: var(--display); font-weight: 750; font-size: 1.35rem; margin: .6rem 0 .2rem; word-break: break-word; }
.item p:last-child { margin-bottom: 0; }
.map { border: 1.5px solid var(--ink); border-radius: var(--radius); overflow: hidden; box-shadow: 10px 10px 0 var(--accent); }
.map iframe { display: block; width: 100%; height: 28rem; border: 0; filter: grayscale(.4) contrast(1.05); }
@media (max-width: 860px) { .contact { grid-template-columns: 1fr; } }
</style>
