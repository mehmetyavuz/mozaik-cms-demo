<template>
  <NavBar v-if="loggedIn()"></NavBar>

  <main class="container mz-main">
    <h1 v-if="loggedIn() && $route.meta.titleKey" class="mz-page-title">{{ $t($route.meta.titleKey) }}</h1>
    <router-view></router-view>
  </main>

  <BsToast toastId="toastPublic"></BsToast>
</template>

<script setup>
import {watch} from 'vue'
import NavBar from '@/components/NavBar.vue'
import { useUserStore } from './stores/userStore.js';
import BsToast from './components/BsToast.vue';
import {useRouter} from 'vue-router'
import {getDemoStatus} from '@/helpers/demo'
import {applyAccent} from '@/helpers/theme'

const userStore = useUserStore()
const router = useRouter()
const loggedIn = () => {
  return !!userStore.user
}

// Panelin vurgu rengi, oturum açılan sitenin rengidir (giriş ekranı kendi seçimini uygular)
watch(
    () => (userStore.user ? userStore.user.themeColor : null),
    (color) => {
      if (userStore.user) {
        applyAccent(color)
      }
    },
    {immediate: true}
)

// Demo kurulumunda kopya silinmişse (süresi dolmuşsa) saklı oturum da geçersizdir
getDemoStatus().then(demo => {
  if (demo && !demo.hasWorkspace && userStore.user) {
    userStore.user = null
    router.push({name: 'login'})
  }
})
</script>
