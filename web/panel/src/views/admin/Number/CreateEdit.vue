<template>
  <TitleBar :route="'number-list'" :previousTitle="$t('number.list')" :title="item.id ? $t('number.edit') : $t('number.create')"></TitleBar>

  <div class="row mb-3">

    <div class="col-6">
      <label class="form-label">{{ $t('common.title') }}</label>
      <input type="text" class="form-control" v-model="item.title">
    </div>

    <div class="col-2">
      <div class="form-check">
        <label class="form-label">{{ $t('number.count') }}</label>
        <input v-model="item.count" type="number" class="form-control"/>
      </div>
    </div>

    <div class="col-2">
      <div class="form-check">
        <label class="form-label">{{ $t('number.order') }}</label>
        <input v-model="item.order" type="number" class="form-control"/>
      </div>
    </div>

    <div class="col-2">
      <label class="form-label">{{ $t('common.language') }}</label>
      <select v-model="item.lang" class="form-select">
        <option value="tr">{{ $t('common.langTr') }}</option>
        <option value="en">{{ $t('common.langEn') }}</option>
      </select>
    </div>
  </div>
  <div class="row mb-3">
    <div class="col-12">
      <label class="form-label">{{ $t('common.body') }}</label>
      <!-- Arayüz dili değişince editör yeni dille baştan kurulur (anahtar sarmalayıcıdadır: editör kendi öğesini değiştirir) -->
      <div :key="$i18n.locale">
        <ckeditor v-model="item.body" :editor="editor" :config="{...editorConfig, language: $i18n.locale}"></ckeditor>
      </div>
    </div>
  </div>


  <button-save @save="save()" :loading="loading"></button-save>

</template>

<script>
import CKEditor from "@ckeditor/ckeditor5-vue"
// import Editor from "ckeditor5-custom-build"
import "@/assets/js/ckeditor/ckeditor.js"
// Editörün yapısında yalnızca Türkçe gömülüdür; İngilizce arayüz için çevirisi ayrıca yüklenir
import "@/assets/js/ckeditor/translations/en.js"

import {HTTP, API_BASE_URL} from '@/helpers/http'
import {Toast} from 'bootstrap'
import TitleBar from "@/components/TitleBar.vue"
import ButtonSave from "@/components/ButtonSave.vue"
import {useToastStore} from "@/stores/toast"
import {useCommonStore} from "@/stores/common"
import {useUserStore} from "@/stores/userStore";


export default {
  components: {
    ButtonSave, TitleBar,
    ckeditor: CKEditor.component
  },
  data() {
    return {
      editor: ClassicEditor,
      editorConfig: {
        simpleUpload: {
          // Editöre eklenen görsellerin yüklendiği adres
          uploadUrl: API_BASE_URL + '/editor-image-create',

          // Yükleme isteğiyle gönderilen başlıklar
          headers: {
            Authorization: `Bearer ${useUserStore().user.token}`
          }
        }
      },

      loading: false,
      image: null,
      imgSrc: null,
      item: {
        id: null,
        title: '',
        count: 0,
        order: 0,
        lang: 'tr',
        body: ''
      }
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
    if (this.commonStore.selected) {
      this.item = this.commonStore.selected
    }
  },
  methods: {
    save() {
      this.loading = true
      const formData = new FormData()

      if (this.item.id) {
        formData.append('id', this.item.id)
      } else {
        const userStore = useUserStore()
        formData.append('domain', userStore.user.domain)
      }

      formData.append('count', this.item.count)
      formData.append('title', this.item.title)
      formData.append('lang', this.item.lang)
      formData.append('body', this.item.body)
      formData.append('order', this.item.order)

      if (this.item.id) {
        const path = '/number-admin-update'
        HTTP.put(path, formData)
            .then(response => {
              console.log(path, response)
              this.toastStore.message = `<div class="alert alert-success" role="alert">
                                    ${this.$t('common.updated')}
                                </div>`

              this.$router.push({name: 'number-list', params: {initialLang: this.item.lang}})
            })
            .catch(err => {
              console.log(path, err)
              this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                ${this.$t('common.saveError')}
                                </div>`
            })
            .then(() => {
              this.tst.show()
              this.loading = false
            })
      } else {
        const path = '/number-admin-create'
        HTTP.post(path, formData)
            .then(response => {
              console.log(path, response)
              this.toastStore.message = `<div class="alert alert-success" role="alert">
                                    ${this.$t('common.updated')}
                                </div>`

              this.$router.push({name: 'number-list', params: {initialLang: this.item.lang}})
            })
            .catch(err => {
              console.log(path, err)
              this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                ${this.$t('common.saveError')}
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