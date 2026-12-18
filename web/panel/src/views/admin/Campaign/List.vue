<template>

  <TableTop @create="$router.push({ name: 'campaign-create' })"
            @switch-lang="switchLang"
            :sortable="false"
            :itemsLength="items.length"
            :selectedLang="selectedLang"></TableTop>

  <div class="row">
    <div class="col-12">
      <table class="table table-striped">
        <thead>
        <tr>
          <th>{{ $t('common.image') }}</th>
          <th>{{ $t('common.title') }}</th>
          <th>{{ $t('campaign.date') }}</th>
          <th>{{ $t('common.link') }}</th>
          <th class="text-center">{{ $t('common.isPublished') }}</th>
          <th class="text-center">{{ $t('common.edit') }}</th>
        </tr>
        </thead>
        <tbody>
        <tr v-if="items.length > 0" v-for="(item, index) in items" :key="'row-' + index"
            class="align-middle table-success"
            :class="{ 'table-danger': !item.isPublished }">
          <td>
            <img :src="sourcePath + item.imageUrl" style="max-height: 200px; max-width: 150px;">
          </td>
          <td>{{ item.title }}</td>
          <td>{{ this.getDates(item.startDate, item.finishDate) }}</td>
          <td>
            <a v-if="item.link !== '#'" :href="item.link" target="_blank" rel="noopener noreferrer">
              {{ item.link }}
            </a>
            <span v-else>-</span>
          </td>
          <td class="text-center">{{ item.isPublished ? $t('common.yes') : $t('common.no') }}</td>
          <td class="text-center">

            <edit-remove-buttons :element="item"
                                 :sorting="false"
                                 @edit="edit"
                                 @remove="remove"></edit-remove-buttons>
          </td>
        </tr>
        <tr v-else>
          <table-loading :colspan="6" :isEmpty="items.length < 1" :loading="loading"></table-loading>
        </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script>
import {HTTP} from '@/helpers/http'
import {useUserStore} from '@/stores/userStore.js'
import {useToastStore} from '@/stores/toast.js'
import {Toast} from 'bootstrap'
import {useCommonStore} from "@/stores/common.js"
import TableTop from "@/components/TableTop.vue"
import EditRemoveButtons from "@/components/EditRemoveButtons.vue";
import TableLoading from "@/components/TableLoading.vue";


export default {
  components: {TableLoading, EditRemoveButtons, TableTop},
  props: ['initialLang'],
  setup() {
    const commonStore = useCommonStore()
    const sourcePath = commonStore.sourcePath

    const toastStore = useToastStore()
    const toast = document.getElementById("toastPublic")
    const tst = Toast.getOrCreateInstance(toast)

    return {sourcePath, toastStore, tst}
  },
  data() {
    return {
      items: [],
      allItems: [],
      selectedLang: 'tr',
      loading: false
    }
  },
  mounted() {
    if (this.initialLang) {
      this.selectedLang = this.initialLang
    }
    this.fetchData()
  },
  methods: {
    fetchData() {
      this.loading = true
      const userStore = useUserStore()
      HTTP.get('/campaign-admin-get', {params: {domain: userStore.user.domain}})
          .then(response => {
            console.log('campaign-admin-get:', response)
            this.allItems = response.data
            this.items = response.data.filter(r => r.lang === this.selectedLang)
          })
          .catch(err => {
            console.log('campaign-admin-get :', err)

            this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                   ${this.$t('common.fetchError')}
                                        </div>`
            this.tst.show()
          })
          .then(() => this.loading = false)
    },
    switchLang() {
      this.selectedLang = this.selectedLang === 'tr' ? 'en' : 'tr'
      this.items = this.allItems.filter(r => r.lang === this.selectedLang)
    },
    edit(item) {
      const commonStore = useCommonStore()
      item.startDate = item.startDate.substring(0, item.startDate.indexOf('T'))
      item.finishDate = item.finishDate.substring(0, item.finishDate.indexOf('T'))
      commonStore.selected = item
      this.$router.push({name: 'campaign-edit'})
    },
    remove({id, title}) {
      const confirmed = confirm(this.$t('campaign.confirmDelete', {title}))
      console.log(`remove ${id} ${confirmed}`)
      if (confirmed) {

        HTTP.delete('/campaign-admin-remove', {data: {id: id}})
            .then(response => {
              console.log('campaign-admin-remove:', response)
              this.toastStore.message = `<div class="alert alert-success" role="alert">
                                            ${this.$t('campaign.deleted', {title: `<strong>${title}</strong>`})}
                                        </div>`
              this.fetchData()
            })
            .catch(err => {
              console.log('campaign-admin-remove:', err)
              this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                            ${this.$t('campaign.deleteError', {title: `<strong>${title}</strong>`})}
                                        </div>`
            })
            .then(() => {
              this.tst.show()
            })
      }
    },
    getDates(start, end) {
      const s = new Date(start)
      const e = new Date(end)
      const ms = s.toLocaleString(this.$i18n.locale, {month: 'short'})
      const me = e.toLocaleString(this.$i18n.locale, {month: 'short'})
      const ys = s.getFullYear()
      const ye = e.getFullYear()
      let left = s.getDate().toString()
      if (ms !== me) left += ' ' + ms
      if (ys !== ye) left += ' ' + ys.toString()
      return `${left} - ${e.getDate()} ${me} ${ye}`
    }
  },
}
</script>