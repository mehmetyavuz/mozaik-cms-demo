<template>
  <TitleBar :route="'content-list'" :previousTitle="$t('content.list')" :title="$t('content.edit')"></TitleBar>
  <hr>

  <div class="row mb-3">
    <div v-if="internalLink.length > 0 && (!item.externalLink || item.externalLink === '')"
         class="col-12 mb-3">
      <em><a :href="internalLink" target="blank">{{ internalLink }}</a></em>
    </div>

    <div class="col-9">
      <label class="form-label">{{ $t('common.title') }}</label>
      <input type="text" class="form-control" v-model="item.title">
    </div>

    <div class="col-3">
      <label class="form-label">{{ $t('common.language') }}</label>
      <select v-model="item.lang" class="form-select">
        <option value="tr">{{ $t('common.langTr') }}</option>
        <option value="en">{{ $t('common.langEn') }}</option>
      </select>
    </div>
  </div>

  <div v-if="item.pageType == 1">
    <page-view :item="item"></page-view>
  </div>
  <div v-if="item.pageType == 2">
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
import {useContentEditStore} from "@/stores/contentEdit";

import BlockView from "./BlockView.vue"
import PageView from "./PageView.vue";
import {siteLinkUrl} from "@/helpers/site";

export default {
  components: {
    TitleBar,
    PageView,
    BlockView,
    ButtonSave,
  },
  props: ['id'],
  data() {
    return {
      loading: false,
      internalLink: '',
      item: {},
    }
  },
  setup() {
    const toastStore = useToastStore()
    const toast = document.getElementById("toastPublic")
    const tst = Toast.getOrCreateInstance(toast)

    const userStore = useUserStore()
    const contentEditStore = useContentEditStore()

    return {toastStore, tst, userStore, contentEditStore}
  },
  mounted() {
    this.getContent()
  },
  methods: {
    getContent() {
      HTTP.get('/content-admin-get', {params: {contentId: this.id}})
          .then(response => {
            this.item = response.data

            if (this.item.pageType == 1) {
              this.contentEditStore.images = this.item.medias.filter(m => m.mediaType === 1)
              this.contentEditStore.files = this.item.medias.filter(m => m.mediaType === 2)
            }

            if (this.item.link.indexOf('.') > -1) {
              this.item.externalLink = this.item.link
            } else {
              this.internalLink = siteLinkUrl(this.userStore.user.domain, this.item.lang, this.item.link) || ''
            }
          })
          .catch(err => {
            console.log('content-admin-get :', err)

            this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                   ${this.$t('common.fetchError')}
                                        </div>`
            this.tst.show()
          })
    },
    save() {
      this.loading = true
      const formData = new FormData()
      formData.append('id', this.item.id)
      formData.append('title', this.item.title)
      formData.append('lang', this.item.lang)
      formData.append('pageType', this.item.pageType)
      formData.append('isPublished', this.item.isPublished)

      let postUrl = '/content-admin-update'

      if (this.item.pageType == '1') {

        formData.append('body', this.item.body)
        formData.append('category', this.item.category)
        formData.append('atTop', this.item.atTop)

        if (this.item.externalLink && this.item.externalLink.length > 0)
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
          if (image.id) {
            medias[medias.length - 1].id = image.id
          }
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
          if (file.id) {
            medias[medias.length - 1].id = file.id
          }
          if (typeof file.file === 'object') {
            medias[medias.length - 1].file = file.file
          }
        }

        for (const [i, media] of medias.entries()) {
          if (media.id) {
            formData.append(`medias[${i}].id`, media.id)
          }
          if (media.file) {
            formData.append(`medias[${i}].file`, media.file, media.file.name)
          }
          formData.append(`medias[${i}].description`, media.description ?? media.file.name)
          formData.append(`medias[${i}].order`, media.order)
          formData.append(`medias[${i}].status`, media.status)
        }
      } else {

        postUrl = '/content-admin-update-block-page'

        for (const [i, block] of this.item.blockList.entries()) {
          if (block.id) {
            formData.append(`blockList[${i}].id`, block.id)
          }
          formData.append(`blockList[${i}].userName`, block.username)
          formData.append(`blockList[${i}].subtitle`, block.subtitle)
          formData.append(`blockList[${i}].order`, block.order)
        }
      }

      const headers = {'Content-Type': 'multipart/form-data'}

      HTTP.put(postUrl, formData, {headers})
          .then(response => {
            console.log(postUrl, response)
            this.toastStore.message = `<div class="alert alert-success" role="alert">
                                    ${this.$t('common.updated')}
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
    },
  },
}
</script>