<template>
  <component :is="template" :pageData="pageData"/>
</template>

<script setup>
import {onMounted, ref} from "vue";
import {useI18n} from "vue-i18n"
import {useHead} from "@vueuse/head";
import {useSiteStore} from "@/stores/site";
import {HTTP} from "@/helpers/http-common";

import HomeCorporate from "@/components/templates/HomeCorporate.vue";
import HomeMagazine from "@/components/templates/HomeMagazine.vue";
import HomeShowcase from "@/components/templates/HomeShowcase.vue";
import HomeCommunity from "@/components/templates/HomeCommunity.vue";
import NotFound from "@/views/NotFound.vue";

const {locale} = useI18n()
const site = useSiteStore().site

useHead({
  title: site.name,
  meta: [{name: 'description', content: site.name}]
})

// Ana sayfa şablonu kiracının ayarından gelir (genel yönetim panelinde seçilir)
const MAGAZINE = 2
const template = {1: HomeCorporate, 2: HomeMagazine, 3: HomeShowcase, 4: HomeCommunity}[site.template] || NotFound

const pageData = ref({})

onMounted(() => {
  if (!site.domain) return
  const request = site.template === MAGAZINE
      ? HTTP.get('content-get-news-main-page', {params: {domain: site.domain, lang: locale.value, count: 3}})
          .then(response => ({rows: response.data}))
      : HTTP.get('get-main-page', {params: {domain: site.domain, lang: locale.value, contentLimit: 10}})
          .then(response => response.data)

  request
      .then(data => {
        pageData.value = data
      })
      .catch(error => console.log('ana sayfa', error))
})
</script>
