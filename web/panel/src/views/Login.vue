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

      <div data-in>
        <label class="form-label" :for="sites.length > 0 ? null : 'formDomain'" id="labelDomain">{{ $t('login.site') }}</label>
        <div v-if="sites.length > 0" class="mz-site-picker" role="radiogroup" aria-labelledby="labelDomain">
          <button v-for="site in sites" :key="site.domain" type="button" role="radio"
                  class="mz-site-option" :style="{'--site': siteColor(site)}"
                  :aria-checked="site.domain === domain ? 'true' : 'false'"
                  @click="selectSite(site)">
            <span class="mz-site-tile"></span>
            <span>
              <span class="mz-site-name">{{ site.title }}</span>
              <span class="mz-site-domain">{{ site.domain }}</span>
            </span>
          </button>
        </div>
        <input v-else v-model="domain" type="text" id="formDomain" class="form-control mb-3"
               :placeholder="$t('login.domainPlaceholder')"/>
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
import {applyAccent, normalizeColor, DEFAULT_ACCENT} from "@/helpers/theme";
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
      domain: '',
      username: null,
      password: null,
      loading: false,
      error: '',
      demo: null,
      sites: []
    }
  },
  mounted() {
    applyAccent(DEFAULT_ACCENT)
    staggerIn(this.$refs.form.querySelectorAll('[data-in]'), {step: 70, distance: 18, duration: 700})
    this.prepareDemo()
  },
  methods: {
    siteColor(site) {
      return normalizeColor(site.themeColor)
    },
    // Seçilen sitenin rengi giriş ekranının vurgu rengi olur
    selectSite(site) {
      this.domain = site.domain
      applyAccent(site.themeColor)
    },
    // Demo kurulumunda giriş bilgileri hazır gelir ve site listeden seçilir
    async prepareDemo() {
      this.demo = await getDemoStatus()
      if (!this.demo) {
        return
      }
      this.username = this.demo.userName
      this.password = this.demo.password

      HTTP.get('sitegetall')
          .then(res => {
            this.sites = res.data.filter(site => site.status)
            const selected = this.sites.find(site => site.domain === this.domain) || this.sites[0]
            if (selected) {
              this.selectSite(selected)
            }
          })
          .catch(err => {
            console.log('sitegetall', err)
          })
    },
    login() {
      this.loading = true
      this.error = ''
      const domain = (this.domain || '').trim()
      const site = this.sites.find(s => s.domain === domain)
      HTTP.post('login',
          {
            domain: domain,
            username: this.username,
            password: this.password,
          })
          .then(res => {
            // Site adı, şablonu ve rengi biliniyorsa oturumla birlikte saklanır;
            // bilinmiyorsa üst çubuk get-template ile tamamlar
            this.userStore.user = {
              username: res.data.userName,
              token: res.data.token,
              domain: domain,
              siteName: site ? site.title : domain,
              templateId: site ? site.templateId : 0,
              themeColor: site ? normalizeColor(site.themeColor) : null
            }
            this.$router.push({name: "content-list"})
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
