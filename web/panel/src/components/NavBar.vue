<template>
  <nav class="mz-nav">
    <div class="container mz-nav-inner">
      <router-link class="mz-wordmark" :to="{name:'content-list'}" title="Mozaik">
        <span class="mz-mark"></span>mozaik
      </router-link>

      <ul class="mz-links">
        <li>
          <router-link :to="{name:'content-list'}">{{ $t('nav.contents') }}</router-link>
        </li>
        <li>
          <router-link :to="{name:'menu-list'}">{{ $t('nav.menu') }}</router-link>
        </li>
        <li>
          <router-link :to="{name:'slider-list'}">{{ $t('nav.sliders') }}</router-link>
        </li>

        <!-- Yalnızca "Kurumsal" şablonunda (şablon 1) bulunan içerik tipleri -->
        <template v-if="templateID === 1">
          <li>
            <router-link :to="{name:'campaign-list'}">{{ $t('nav.campaigns') }}</router-link>
          </li>
          <li>
            <router-link :to="{name:'publication-list'}">{{ $t('nav.publications') }}</router-link>
          </li>
          <li>
            <router-link :to="{name:'service-list'}">{{ $t('nav.services') }}</router-link>
          </li>
          <li>
            <router-link :to="{name:'number-list'}">{{ $t('nav.numbers') }}</router-link>
          </li>
        </template>

        <li>
          <router-link to='/ayarlar'>{{ $t('nav.settings') }}</router-link>
        </li>
      </ul>

      <div class="mz-nav-side">
        <a :href="siteUrl" target="_blank" rel="noopener" class="mz-tenant"
           :title="$t('nav.openSite', {domain})">
          <span class="mz-dot"></span>
          {{ siteName }}
          <i class="bi bi-box-arrow-up-right small"></i>
        </a>
        <LangSwitch></LangSwitch>
        <span class="mz-user">{{ userStore.user.username }}</span>
        <button @click="logout" class="mz-btn-ghost">{{ $t('nav.logout') }}</button>
      </div>
    </div>
  </nav>
</template>

<script setup>
import {useUserStore} from '@/stores/userStore'
import {useRouter} from 'vue-router'
import {HTTP} from "../helpers/http";
import {computed} from "vue";
import {endDemo} from "@/helpers/demo";
import {siteHomeUrl} from "@/helpers/site";
import {normalizeColor} from "@/helpers/theme";
import {getLocale} from "@/lang/i18n";
import LangSwitch from "@/components/LangSwitch.vue";

const userStore = useUserStore()
const router = useRouter()

const logout = async () => {
  // Demo kurulumunda ziyaretçiye özel kopya da silinir (demo değilse istek yok sayılır)
  await endDemo()
  for (const key of Object.keys(localStorage)) {
    if (key.startsWith('panel.')) {
      localStorage.removeItem(key)
    }
  }
  userStore.user = null
  router.push({name: 'login'})
}

const domain = userStore.user.domain
// Sitenin ana sayfası arayüz dilinde açılır (burada içerik dili yoktur)
const siteUrl = computed(() => siteHomeUrl(domain, getLocale()))

// Şablon, site adı ve vurgu rengi oturumla birlikte saklanır; sayfa yenilenince beklemeden uygulanır
const templateID = computed(() => (userStore.user ? userStore.user.templateId || 0 : 0))
const siteName = computed(() => (userStore.user && userStore.user.siteName) || domain)

const getService = 'get-template'
HTTP.get(getService, {params: {domain: domain}})
    .then(response => {
      if (!userStore.user) {
        return
      }
      userStore.user.templateId = response.data.templateId
      userStore.user.siteName = response.data.name || domain
      userStore.user.themeColor = normalizeColor(response.data.themeColor)
    })
    .catch(error => console.log(getService, error))
</script>
