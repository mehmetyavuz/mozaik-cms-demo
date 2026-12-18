<template>
  <TitleBar :route="'campaign-list'" :previousTitle="$t('campaign.list')" :title="$t('campaign.create')"></TitleBar>

  <div class="row mb-3">
    <div class="col-6">

      <div class="mb-3">
        <label class="form-label">{{ $t('common.title') }}</label>
        <input type="text" class="form-control" v-model="title">
      </div>

      <div class="mb-3">
        <label class="form-label">{{ $t('common.link') }}</label>
        <input type="url" class="form-control" v-model="link">
      </div>

      <div class="row">
        <div class="col-6 mb-3">
          <label class="form-label">{{ $t('campaign.startDate') }}</label>
          <input type="date" class="form-control" v-model="startDate">
        </div>

        <div class="col-6 mb-3">
          <label class="form-label">{{ $t('campaign.finishDate') }}</label>
          <input type="date" class="form-control" v-model="finishDate">
        </div>
      </div>

      <div class="mb-3">
        <label class="form-label">{{ $t('common.language') }}</label>
        <select v-model="lang" class="form-select">
          <option value="tr">{{ $t('common.langTr') }}</option>
          <option value="en">{{ $t('common.langEn') }}</option>
        </select>
      </div>

      <div class="mb-3">
        <div class="form-check">
          <input v-model="isPublished" type="checkbox" id="checkbox" class="form-check-input"/>
          <label for="checkbox" class="form-check-label">
            {{ $t('common.isPublished') }}
          </label>
        </div>
      </div>

    </div>

    <div class="col-6">
      <label class="form-label">{{ $t('common.image') }}</label>
      <input type="file" class="form-control" ref="file" @change="uploadFile">
      <img v-if="imgSrc" :src="imgSrc" class="mt-3" style="max-height: 200px; max-width: 150px;">
    </div>
  </div>


  <button-save @save="save()" :loading="loading"></button-save>

</template>

<script>
import {HTTP} from '@/helpers/http'
import {Toast} from 'bootstrap'
import TitleBar from "@/components/TitleBar.vue";
import ButtonSave from "@/components/ButtonSave.vue"
import {useToastStore} from "@/stores/toast";
import {useUserStore} from "@/stores/userStore";


export default {
  components: {ButtonSave, TitleBar},
  data() {
    return {
      imgSrc: null,
      loading: false,
      image: null,
      title: null,
      link: null,
      startDate: null,
      finishDate: null,
      lang: 'tr',
      isPublished: true,
    }
  },
  setup() {
    const toastStore = useToastStore()
    const toast = document.getElementById("toastPublic")
    const tst = Toast.getOrCreateInstance(toast)

    return {toastStore, tst}
  },
  methods: {
    uploadFile() {
      if (this.$refs.file.files.length > 0) {
        this.image = this.$refs.file.files[0]
        this.imgSrc = URL.createObjectURL(this.image)
      } else {
        this.imgSrc = null
        this.image = null
      }
    },
    save() {
      this.loading = true
      const userStore = useUserStore()
      const formData = new FormData()
      formData.append('domain', userStore.user.domain)
      formData.append('lang', this.lang)
      formData.append('title', this.title)
      formData.append('link', this.link)
      formData.append('startDate', this.startDate)
      formData.append('finishDate', this.finishDate)
      formData.append('imageUrl', this.image)
      formData.append('isPublished', this.isPublished)
      const headers = {'Content-Type': 'multipart/form-data'}

      HTTP.post('/campaign-admin-create', formData, {headers})
          .then(response => {
            console.log('campaign-admin-create:', response)
            this.toastStore.message = `<div class="alert alert-success" role="alert">
                                    ${this.$t('common.saved')}
                                </div>`

            this.$router.push({name: 'campaign-list', params: {initialLang: this.lang}})
          })
          .catch(err => {
            console.log('campaign-admin-create:', err)
            this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                ${this.$t('common.saveError')}
                                </div>`
          })
          .then(() => {
            this.tst.show()
            this.loading = false
          })
    }
  },
}
</script>