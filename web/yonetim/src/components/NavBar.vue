<template>
  <nav v-if="loggedIn" class="mz-nav">
    <div class="container mz-nav-inner">
      <router-link class="mz-wordmark" to="/sites" title="Mozaik">
        <span class="mz-mark"></span>mozaik
      </router-link>

      <ul class="mz-links">
        <li>
          <router-link to='/sites'>{{ $t('nav.sites') }}</router-link>
        </li>
        <li>
          <router-link to='/people'>{{ $t('nav.users') }}</router-link>
        </li>
      </ul>

      <div class="mz-nav-side">
        <span class="mz-tenant"><span class="mz-dot"></span>{{ $t('nav.platform') }}</span>
        <LangSwitch></LangSwitch>
        <span class="mz-user">{{ username }}</span>
        <button @click="logout" class="mz-btn-ghost">{{ $t('nav.logout') }}</button>
      </div>
    </div>
  </nav>
</template>

<script>
import {useUserStore} from '@/stores/userStore'
import {endDemo, getDemoStatus} from '@/helpers/demo'
import LangSwitch from '@/components/LangSwitch.vue'

export default {
  components: {LangSwitch},
  setup() {
    const userStore = useUserStore()
    return {userStore}
  },
  mounted() {
    // Demo kurulumunda kopya silinmişse (süresi dolmuşsa) saklı oturum da geçersizdir
    getDemoStatus().then(demo => {
      if (demo && !demo.hasWorkspace && this.userStore.user) {
        this.userStore.user = null
        this.$router.push({name: 'login'})
      }
    })
  },
  computed: {
    loggedIn() {
      return !!this.userStore.user
    },
    username() {
      return this.userStore.user.username
    }
  },
  methods: {
    async logout() {
      // Demo kurulumunda ziyaretçiye özel kopya da silinir (demo değilse istek yok sayılır)
      await endDemo()
      this.userStore.user = null
      this.$router.push({name: 'login'})
      localStorage.removeItem('yonetim.user')
    }
  }
}
</script>
