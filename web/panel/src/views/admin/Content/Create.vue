<template>
  <TitleBar :route="'content-list'" :previousTitle="$t('content.list')" :title="$t('content.create')"></TitleBar>
  <hr>
  <div class="row mb-3">

    <div class="col-6 mb-3">
      <label class="form-label">{{ $t('common.title') }}</label>
      <input type="text" class="form-control" v-model="item.title">
    </div>

    <div class="col-3 mb-3">
      <label class="form-label">{{ $t('common.language') }}</label>
      <select v-model="item.lang" class="form-select">
        <option value="tr">{{ $t('common.langTr') }}</option>
        <option value="en">{{ $t('common.langEn') }}</option>
      </select>
    </div>

    <div class="col-3 mb-3">
      <label class="form-label">{{ $t('content.pageType') }}</label>
      <select v-model="item.pageType" :disabled="item.externalLink.length > 0"
              class="form-select">
        <option value="1">{{ $t('content.page') }}</option>
        <option value="2">{{ $t('content.block') }}</option>
      </select>
    </div>

  </div>

  <div v-if="item.pageType == 1">
    <page-view :item="item"></page-view>
  </div>
  <div v-else>
    <block-view @add-new-block="newBlock"
                @remove-block="removeBlock"
                :blocks="item.blockList"></block-view>
  </div>

  <div class="row my-4">

    <div class="col-2">
      <div class="form-check">
        <input v-model="item.isPublished" type="checkbox" id="checkbox-published" class="form-check-input"/>
        <label for="checkbox-published" class="form-check-label">
          {{ $t('common.published') }}
        </label>
      </div>
    </div>
  </div>

  <button-save @save="save()" :loading="loading"></button-save>
</template>

<script>
import {Toast} from 'bootstrap'

import {HTTP} from '@/helpers/http'
import TitleBar from "@/components/TitleBar.vue"
import ButtonSave from "@/components/ButtonSave.vue"

import {useToastStore} from "@/stores/toast"
import {useUserStore} from "@/stores/userStore"
import {useContentEditStore} from "@/stores/contentEdit"

import BlockView from "./BlockView.vue"
import PageView from "./PageView.vue"


export default {
  components: {
    TitleBar,
    PageView,
    BlockView,
    ButtonSave,
  },
  data() {
    return {
      loading: false,

      item: {
        title: '',
        lang: 'tr',
        pageType: 1,

        externalLink: '',
        category: null,
        body: '',
        image: null,
        atTop: false,
        isPublished: true,
        blockList: []
      }
    }
  },
  setup() {
    const toastStore = useToastStore()
    const toast = document.getElementById("toastPublic")
    const tst = Toast.getOrCreateInstance(toast)

    const contentEditStore = useContentEditStore()
    contentEditStore.files = []
    contentEditStore.images = []

    return {toastStore, tst, contentEditStore}
  },
  methods: {
    save() {
      this.loading = true
      const formData = new FormData()
      const userStore = useUserStore()
      formData.append('domain', userStore.user.domain)
      formData.append('title', this.item.title)
      formData.append('lang', this.item.lang)
      formData.append('pageType', this.item.pageType)
      formData.append('isPublished', this.item.isPublished)

      let postUrl = '/content-admin-create'

      if (this.item.pageType == '1') {

        formData.append('body', this.item.body)
        formData.append('category', this.item.category)
        formData.append('atTop', this.item.atTop)

        if (this.item.externalLink.length > 0)
          formData.append('externalLink', this.item.externalLink)

        if (this.item.image)
          formData.append('image', this.item.image)

        const medias = []
        for (const image of this.contentEditStore.images) {
          medias.push({
            description: image.description,
            order: this.contentEditStore.images.indexOf(image),
            status: true
          })
          if (typeof image.image === 'object') {
            medias[medias.length - 1].file = image.image
          }
        }

        for (const file of this.contentEditStore.files) {
          medias.push({
            description: file.description,
            order: this.contentEditStore.files.indexOf(file),
            status: true
          })
          if (typeof file.file === 'object') {
            medias[medias.length - 1].file = file.file
          }
        }

        for (const [i, media] of medias.entries()) {
          if (media.file) {
            formData.append(`medias[${i}].file`, media.file, media.file.name)
          }
          formData.append(`medias[${i}].description`, media.description ?? media.file.name)
          formData.append(`medias[${i}].order`, media.order)
          formData.append(`medias[${i}].status`, media.status)
        }
      } else {

        postUrl = '/content-admin-create-block-page'

        for (const [i, block] of this.item.blockList.entries()) {
          formData.append(`blockList[${i}].userName`, block.username)
          formData.append(`blockList[${i}].subtitle`, block.subtitle)
          formData.append(`blockList[${i}].order`, block.order)
        }
      }

      const headers = {'Content-Type': 'multipart/form-data'}

      HTTP.post(postUrl, formData, {headers})
          .then(response => {
            console.log(postUrl, response)
            this.toastStore.message = `<div class="alert alert-success" role="alert">
                                    ${this.$t('common.saved')}
                                </div>`

            this.$router.push({name: 'content-list', params: {initialLang: this.item.lang}})
          })
          .catch(err => {
            console.log(postUrl, err)
            this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                ${this.$t('common.saveError')}
                                </div>`
          })
          .then(() => {
            this.tst.show()
            this.loading = false
          })
    },

    newBlock(block) {
      const listLength = this.item.blockList.length
      const newList = [
        ...this.item.blockList,
        {
          ...block,
          order: listLength
        }
      ]
      newList.sort((a, b) => a.order - b.order)

      this.item.blockList = newList
    },
    removeBlock(index) {
      const sortedList = [...this.item.blockList]
      sortedList.sort((a, b) => a.order - b.order)
      this.item.blockList = sortedList
      this.item.blockList.splice(index, 1)
    }
  },
}
</script>