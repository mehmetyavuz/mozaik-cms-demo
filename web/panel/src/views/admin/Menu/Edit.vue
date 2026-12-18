<template>
  <TitleBar :route="'menu-list'" :previousTitle="$t('menu.list')" :title="$t('menu.edit')"></TitleBar>

  <div class="row mb-3">
    <div class="col-6">

      <div class="mb-3">
        <label class="form-label">{{ $t('common.title') }}</label>
        <input v-model="item.title" type="text" class="form-control">
      </div>

      <div class="mb-3">
        <label class="form-label">{{ $t('menu.parent') }}</label>
        <select v-model="item.parentId" class="form-select">
          <option v-for="m in parentMenuList" :key="m.id"
                  :value="m.id" :disabled="m.id===item.id">
            {{ m.title }}
          </option>
        </select>
      </div>

      <div class="mb-3">
        <label class="form-label">{{ $t('common.language') }}</label>
        <select v-model="item.lang" class="form-select">
          <option value="tr">{{ $t('common.langTr') }}</option>
          <option value="en">{{ $t('common.langEn') }}</option>
        </select>
      </div>

    </div>

    <div class="col">

      <div class="mb-3">
        <label class="form-label">{{ $t('common.link') }}</label>
        <input v-model="item.link" :disabled="item.contentId > -1"
               type="url" class="form-control" placeholder="https://">
      </div>

      <div class="mb-3">
        <label class="form-label">{{ $t('menu.content') }}</label>
        <select v-model="item.contentId" @change="contentChanged" class="form-select">
          <option v-for="c in contentList" :key="c.contentId" :value="c.contentId">
            {{ c.contentId === -1 ? $t('menu.noContent') : c.title }}
          </option>
        </select>
        <div class="form-text">{{ $t('menu.contentHelp') }}</div>
      </div>

    </div>

  </div>

  <div class="row g-4 mb-4">

    <div class="col-auto">
      <div class="form-check">
        <input v-model="item.isPublished" type="checkbox" id="checkboxPublished" class="form-check-input"/>
        <label for="checkboxPublished" class="form-check-label">
          {{ $t('common.published') }}
        </label>
      </div>
    </div>

    <div class="col-auto">
      <div class="form-check">
        <input v-model="item.isPassive" type="checkbox" id="checkboxPassive" class="form-check-input"/>
        <label for="checkboxPassive" class="form-check-label">
          {{ $t('menu.showPassive') }}
        </label>
      </div>
    </div>

  </div>

  <button-save @save="save()" :loading="loading"></button-save>
</template>

<script>
import {HTTP} from '@/helpers/http'
import {Toast} from 'bootstrap'
import TitleBar from "@/components/TitleBar.vue"
import {useToastStore} from "@/stores/toast"
import {useCommonStore} from "@/stores/common"
import {useUserStore} from "@/stores/userStore";
import {useMenuStore} from "@/stores/menuStore";
import ButtonSave from "@/components/ButtonSave.vue"


export default {
  components: {ButtonSave, TitleBar},
  data() {
    return {
      loading: false,
      image: null,
      imgSrc: null,
      contentList: [],
      item: {},
      parentMenuList: []
    }
  },
  watch: {
    'item.lang'(newValue) {
      this.getContentList()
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
    // save metodunda this.item nesnesini post ettiğimiz için
    // children elemanı silinir
    delete this.item.children

    // menünün bağlanabileceği içerik listesi çekilir
    this.getContentList()

    const menuStore = useMenuStore()
    // en dışta konumlandırılacak menüler için
    this.parentMenuList = [{id: 0, title: '-----'}, ...(menuStore.menu || [])]
  },
  methods: {
    contentChanged() {
      this.item.link = this.item.contentId < 0
          ? '#'
          : this.contentList.find(c => c.contentId === this.item.contentId).slug
    },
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

      if (this.item.link === undefined || this.item.link === null) {
        this.item.link = '#'
      }

      HTTP.put('/menu-admin-update', {...this.item})
          .then(response => {
            console.log('menu-admin-update:', response)
            this.toastStore.message = `<div class="alert alert-success" role="alert">
                                    ${this.$t('common.updated')}
                                </div>`

            this.$router.push({name: 'menu-list'})
          })
          .catch(err => {
            console.log('menu-update:', err)
            this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                ${this.$t('common.saveError')}
                                </div>`
          })
          .then(() => {
            this.tst.show()
            this.loading = false
          })
    },
    getContentList() {
      const userStore = useUserStore()
      HTTP.get('/content-admin-get-content-list', {params: {domain: userStore.user.domain, lang: this.item.lang}})
          .then(response => {
            this.contentList = response.data
            this.contentList.unshift({contentId: -1, title: ''})
          })
          .catch(err => {
            console.log('content-admin-get-content-list:', err)
            this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                ${this.$t('common.fetchError')}
                                </div>`
            this.tst.show()
          })
    }
  },
}
</script>