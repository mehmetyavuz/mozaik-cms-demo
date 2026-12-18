<template>
  <TitleBar :route="'publication-list'" :previousTitle="$t('publication.list')" :title="$t('publication.edit')"></TitleBar>

  <div class="row mb-3">
    <div class="col-6">

      <div class="mb-3">
        <label class="form-label">{{ $t('common.title') }}</label>
        <input type="text" class="form-control" v-model="item.title">
      </div>

      <div class="mb-3">
        <label class="form-label">{{ $t('common.link') }}</label>
        <input type="url" class="form-control" v-model="item.link">
      </div>

      <div class="mb-3">
        <label class="form-label">{{ $t('common.language') }}</label>
        <select v-model="item.lang" class="form-select">
          <option value="tr">{{ $t('common.langTr') }}</option>
          <option value="en">{{ $t('common.langEn') }}</option>
        </select>
      </div>

      <div class="mb-3">
        <div class="form-check">
          <input v-model="item.isPublished" type="checkbox" id="checkbox" class="form-check-input"/>
          <label for="checkbox" class="form-check-label">
            {{ $t('common.isPublished') }}
          </label>
        </div>
      </div>

    </div>

    <div class="col-6">
      <label class="form-label">{{ $t('common.image') }}</label>
      <input type="file" class="form-control" ref="file" @change="uploadFile">
      <img v-if="!imgSrc" :src="commonStore.sourcePath + item.imageUrl" class="mt-3"
           style="max-height: 200px; max-width: 150px;">
      <img v-if="imgSrc" :src="imgSrc" class="mt-3" style="max-height: 200px; max-width: 150px;">
    </div>

  </div>
  <div class="row mb-3">
    <div class="col">
    </div>
  </div>


  <button-save @save="save()" :loading="loading"></button-save>

</template>

<script>
import {HTTP} from '@/helpers/http'
import {Toast} from 'bootstrap'
import TitleBar from "@/components/TitleBar.vue"
import ButtonSave from "@/components/ButtonSave.vue"
import {useToastStore} from "@/stores/toast"
import {useCommonStore} from "@/stores/common"


export default {
  components: {ButtonSave, TitleBar},
  data() {
    return {
      loading: false,
      image: null,
      imgSrc: null,
      item: {}
    }
  },
  setup() {
    const toastStore = useToastStore()
    const toast = document.getElementById("toastPublic")
    const tst = Toast.getOrCreateInstance(toast)

    const commonStore = useCommonStore()

    return {toastStore, tst, commonStore}
  },
  mounted() {
    this.item = this.commonStore.selected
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
      const formData = new FormData()
      formData.append('id', this.item.id)
      formData.append('imageUrl', this.image)
      formData.append('title', this.item.title)
      formData.append('link', this.item.link)
      formData.append('lang', this.item.lang)
      formData.append('isPublished', this.item.isPublished)
      const headers = {'Content-Type': 'multipart/form-data'}

      HTTP.put('/publication-admin-update', formData, {headers})
          .then(response => {
            console.log('publication-admin-update:', response)
            this.toastStore.message = `<div class="alert alert-success" role="alert">
                                    ${this.$t('common.updated')}
                                </div>`

            this.$router.push({name: 'publication-list', params: {initialLang: this.item.lang}})
          })
          .catch(err => {
            console.log('publication-admin-update:', err)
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