<template>
  <form ref="form" class="mz-login" @submit.prevent="login">
    <div class="mz-login-card">
      <div class="mz-login-top" data-in>
        <span class="mz-wordmark is-dark"><span class="mz-mark"></span>mozaik</span>
        <LangSwitch></LangSwitch>
      </div>
      <h1 data-in>{{ $t('login.heading') }}</h1>
      <p class="mz-login-lead" data-in>{{ $t('login.lead') }}</p>

      <div v-if="demo" class="mz-demo-note" data-in>
        <span class="mz-badge">{{ $t('login.demoBadge') }}</span><br>
        {{ $t('login.demoNote', {minutes: demo.idleMinutes}) }}
      </div>

      <div class="row g-3 mb-4" data-in>
        <div class="col-sm-6">
          <label for="formUser" class="form-label">{{ $t('login.username') }}</label>
          <input v-model="username" type="text" id="formUser" class="form-control" autocomplete="username"/>
        </div>
        <div class="col-sm-6">
          <label for="formPassword" class="form-label">{{ $t('login.password') }}</label>
          <input v-model="password" type="password" id="formPassword" class="form-control"
                 autocomplete="current-password"/>
        </div>
      </div>

      <div v-if="error" class="alert alert-danger" role="alert">{{ error }}</div>

      <button :disabled="loading" type="submit" class="btn btn-lg btn-primary w-100" data-in>
        <div v-if="loading" class="spinner-border spinner-border-sm" role="status">
          <span class="visually-hidden">{{ $t('login.submitting') }}</span>
        </div>
        <span v-else>
          {{ $t('login.submit') }} <i class="bi bi-arrow-right ms-1"></i>
        </span>
      </button>
    </div>
  </form>
</template>

<script>
import {useUserStore} from "@/stores/userStore.js";
import {HTTP} from "@/helpers/http";
import {getDemoStatus} from "@/helpers/demo";
import {staggerIn} from "@/helpers/motion";
import LangSwitch from "@/components/LangSwitch.vue";

export default {
  components: {LangSwitch},
  setup() {
    const userStore = useUserStore()
    return {userStore}
  },
  data() {
    return {
      username: null,
      password: null,
      loading: false,
      error: '',
      demo: null
    }
  },
  async mounted() {
    staggerIn(this.$refs.form.querySelectorAll('[data-in]'), {step: 70, distance: 18, duration: 700})
    // Demo kurulumunda giriş bilgileri hazır gelir
    this.demo = await getDemoStatus()
    if (this.demo) {
      this.username = this.demo.userName
      this.password = this.demo.password
    }
  },
  methods: {
    login() {
      this.loading = true
      this.error = ''
      // Platform oturumu alan adı verilmeden açılır: belirteç hiçbir siteye bağlı değildir
      HTTP.post('login',
          {
            userName: this.username,
            password: this.password
          })
          .then(res => {
            this.userStore.user = {
              username: res.data.userName,
              token: res.data.token
            }
            this.$router.push('/sites')
          })
          .catch(err => {
            console.log(err)
            this.error = err.response && typeof err.response.data === 'string'
                ? err.response.data
                : this.$t('login.failed')
          })
          .then(() => {
            this.loading = false
          })
    }
  },
}
</script>
