<template>
  <div class="row mb-3">
    <div class="col-2">
      <label class="form-label">{{ $t('common.language') }}</label>
      <select v-model="lang" class="form-select" @change="fetchData()">
        <option value="tr">{{ $t('common.langTr') }}</option>
        <option value="en">{{ $t('common.langEn') }}</option>
      </select>
    </div>
  </div>
  <div class="row mb-3">
    <div class="col-6">
      <label class="form-label">{{ $t('settings.siteName') }}</label>
      <input type="text" class="form-control" v-model="items.name">
    </div>
    <div class="col-6">
      <label class="form-label">{{ $t('settings.email') }}</label>
      <input type="email" class="form-control" v-model="items.email">
    </div>
  </div>
  <div class="row mb-3">
    <div class="col-3">
      <label class="form-label">{{ $t('settings.phone') }}</label>
      <input type="tel" class="form-control" v-model="items.phone1" pattern="[0-9]{3}-[0-9]{3}-[0-9]{4}">
    </div>
    <div class="col-3">
      <label class="form-label">{{ $t('settings.fax') }}</label>
      <input type="tel" class="form-control" v-model="items.phone2" pattern="[0-9]{3}-[0-9]{3}-[0-9]{4}">
    </div>
    <div class="col-6">
      <label class="form-label">{{ $t('settings.kep') }}</label>
      <input type="email" class="form-control" v-model="items.kep">
    </div>
  </div>
  <div class="row mb-3">
    <div class="col-6">
      <label class="form-label">{{ $t('settings.address') }}</label>
      <input type="text" class="form-control" v-model="items.address">
    </div>
    <div class="col-6">
      <label class="form-label">Youtube</label>
      <input type="url" class="form-control" v-model="items.youtube">
    </div>
  </div>
  <div class="row mb-3">
    <div class="col-6">
      <label class="form-label">Twitter</label>
      <input type="url" class="form-control" v-model="items.twitter">
    </div>
    <div class="col-6">
      <label class="form-label">Facebook</label>
      <input type="url" class="form-control" v-model="items.facebook">
    </div>
  </div>
  <div class="row mb-3">
    <div class="col-6">
      <label class="form-label">Instagram</label>
      <input type="url" class="form-control" v-model="items.instagram">
    </div>
    <div class="col-6 mb-3">
      <label class="form-label">Linkedin</label>
      <input type="url" class="form-control" v-model="items.linkedin">
    </div>
  </div>
  <div class="row mb-4">
    <div class="col-6">
      <label class="form-label">{{ $t('settings.mapLabel') }}</label>
      <textarea class="form-control" style="height:150px; word-wrap: break-word;" v-model="items.map"></textarea>
    </div>
    <div v-if="items.map" class="col-6">
      <p class="mb-1"><em>{{ $t('settings.mapPreview') }}</em></p>
      <iframe :src="items.map" width="600" height="225" style="border:0;" allowfullscreen="" loading="lazy"
              referrerpolicy="no-referrer-when-downgrade"></iframe>
    </div>
  </div>


  <button-save @save="save()" :loading="loading"></button-save>

</template>

<script>
import {Toast} from 'bootstrap'
import {HTTP} from '@/helpers/http'
import ButtonSave from "@/components/ButtonSave.vue"
import {useUserStore} from '@/stores/userStore'
import {useToastStore} from "@/stores/toast"


export default {
  components: {ButtonSave},
  setup() {
    const toastStore = useToastStore()
    const toast = document.getElementById("toastPublic")
    const tst = Toast.getOrCreateInstance(toast)

    const userStore = useUserStore()
    const domain = userStore.user.domain
    return {toastStore, tst, domain}
  },
  data() {
    return {
      loading: false,
      lang: 'tr',
      items: {
        // id: 1,
        name: "",
        phone1: "",
        phone2: "",
        youtube: "",
        kep: "",
        email: "",
        twitter: "",
        linkedin: "",
        facebook: "",
        instagram: "",
        map: "",
        address: ""
      },
      isNew: false
    }
  },
  watch: {
    // Embeded google harita kodundan linki ayıklama
    'items.map'(newItems, oldItems) {
      if (newItems) {
        let url = newItems.substring(newItems.indexOf('https://'))
        let endOfUrl = url.indexOf('"')
        if (endOfUrl > -1) {
          url = url.substring(0, endOfUrl)
          this.items.map = url
        }
      }
    }
  },
  mounted() {
    this.fetchData()
  },
  methods: {
    fetchData() {
      const getService = 'contact-admin-get'
      HTTP.get(getService, {params: {domain: this.domain, lang: this.lang}})
          .then(response => {
            if (response.data == '-1') {
              this.isNew = true
              this.items = {
                name: "",
                phone1: "",
                phone2: "",
                youtube: "",
                kep: "",
                email: "",
                twitter: "",
                linkedin: "",
                facebook: "",
                instagram: "",
                map: "",
                address: ""
              }
            } else {
              this.isNew = false
              this.items = response.data
            }
          })
          .catch(err => {
            console.log(getService, err)
          })
    },
    save() {
      this.loading = true

      if (this.isNew) {
        const service = 'contact-admin-create'
        HTTP.post(service, {...this.items, domain: this.domain, lang: this.lang})
            .then(response => {
              console.log(service, response)
              this.toastStore.message = `<div class="alert alert-success" role="alert">
                                            ${this.$t('settings.saved')}
                                        </div>`
              // yeni kaydın kimliği için bilgiler yeniden çekilir
              this.fetchData()
            })
            .catch(err => {
              console.log(service, err)
              this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                        ${this.$t('settings.saveError')}
                                        </div>`
            })
            .then(() => {
              this.tst.show()
              this.loading = false
            })
      } else {
        const service = 'contact-admin-update'
        HTTP.put(service, {...this.items})
            .then(response => {
              console.log(service, response)
              this.toastStore.message = `<div class="alert alert-success" role="alert">
                                            ${this.$t('settings.saved')}
                                        </div>`
              // yeni kaydın kimliği için bilgiler yeniden çekilir
              this.fetchData()
            })
            .catch(err => {
              console.log(service, err)
              this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                        ${this.$t('settings.saveError')}
                                        </div>`
            })
            .then(() => {
              this.tst.show()
              this.loading = false
            })
      }
    }
  },
}
</script>