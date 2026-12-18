<template>

  <TableTop @create="$router.push({ name: 'content-create' })"
            @switch-lang="switchLang"
            :sortable="false"
            :selectedLang="selectedLang"></TableTop>

  <div class="row">
    <div class="col-12">
      <table class="table table-striped">
        <thead>
        <tr>
          <th>{{ $t('common.title') }}</th>
          <th>{{ $t('common.link') }}</th>
          <th>{{ $t('content.type') }}</th>
          <th class="text-center">{{ $t('content.category') }}</th>
          <th class="text-center">{{ $t('common.isPublished') }}</th>
          <th class="text-center col-2">{{ $t('common.edit') }}</th>
        </tr>
        </thead>
        <tbody>
        <tr v-if="items.length > 0" v-for="(item, index) in items" :key="'row-' + index"
            class="align-middle table-success"
            :class="{ 'table-danger': !item.isPublished }">
          <td>{{ item.title }}</td>
          <td>
            <a v-if="item.link !== '#'" :href="linkUrl(item)" target="_blank" rel="noopener noreferrer">
              {{ item.link }}
            </a>
            <span v-else>-</span>
          </td>
          <td>{{ item.pageType === 1 ? $t('content.page') : $t('content.block') }}</td>
          <td class="text-center">{{ commonStore.categories[item.category] }}</td>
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

      <nav v-if="pageCount > 0" :aria-label="$t('common.pagination')">
        <ul class="pagination justify-content-center">
          <li class="page-item" :class="{'disabled': currentPage === 1}">
            <button class="page-link" @click="fetchItems(currentPage - 1)" :aria-label="$t('common.previous')">
              <span aria-hidden="true">&laquo;</span>
            </button>
          </li>

          <li v-for="i in pageCount" :key="'paging' + i" class="page-item">
            <button class="page-link" @click="fetchItems(i)"
                    :class="{'active': i === currentPage}">
              {{ i }}
            </button>
          </li>

          <li class="page-item" :class="{'disabled': currentPage === pageCount}">
            <button class="page-link" @click="fetchItems(currentPage + 1)" :aria-label="$t('common.next')">
              <span aria-hidden="true">&raquo;</span>
            </button>
          </li>
        </ul>
      </nav>

    </div>
  </div>
</template>

<script>
import {HTTP} from '@/helpers/http'
import {useUserStore} from '@/stores/userStore'
import {useToastStore} from '@/stores/toast'
import {Toast} from 'bootstrap'
import EditRemoveButtons from "@/components/EditRemoveButtons.vue";
import TableTop from "@/components/TableTop.vue";
import TableLoading from "@/components/TableLoading.vue";
import {useCommonStore} from "@/stores/common";
import {siteLinkUrl} from "@/helpers/site";


export default {
  components: {TableLoading, TableTop, EditRemoveButtons},
  props: ['initialLang'],
  setup() {

    const toastStore = useToastStore()
    const toast = document.getElementById("toastPublic")
    const tst = Toast.getOrCreateInstance(toast)

    const commonStore = useCommonStore()

    return {toastStore, tst, commonStore}
  },
  data() {
    return {
      items: [],
      selectedLang: 'tr',
      loading: false,
      currentPage: 1,
      count: 20,
      total: 0,
    }
  },
  mounted() {
    if (this.initialLang) {
      this.selectedLang = this.initialLang
    }
    this.fetchItems()
  },
  computed: {
    pageCount() {
      return Math.ceil(this.total / this.count)
    }
  },
  methods: {
    fetchItems(page = this.currentPage) {
      this.currentPage = page
      this.loading = true

      const userStore = useUserStore()
      const params = {
        domain: userStore.user.domain,
        lang: this.selectedLang,
        take: this.count,
        pageIndex: this.currentPage - 1
      }
      const getService = 'content-admin-get-list'

      HTTP.get(getService, {params: params})
          .then(response => {
            this.items = response.data.dtoAdminContentList
            this.total = response.data.totalCount
          })
          .catch(err => {
            console.log(getService, err)

            this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                   ${this.$t('common.fetchError')}
                                        </div>`
            this.tst.show()
          })
          .then(() => {
            this.loading = false
          })
    },
    linkUrl(item) {
      // Oturum kapatılırken liste bir kez daha çizilir; o anda kullanıcı yoktur
      const user = useUserStore().user
      return user ? siteLinkUrl(user.domain, item.lang, item.link) : null
    },
    switchLang() {
      this.selectedLang = this.selectedLang === 'tr' ? 'en' : 'tr'
      this.fetchItems(1)
    },
    edit(item) {
      this.$router.push({name: 'content-edit', params: {id: item.id}})
    },
    remove({id, title}) {
      const confirmed = confirm(this.$t('content.confirmDelete', {title}))
      console.log(`remove ${id} ${confirmed}`)
      if (confirmed) {

        HTTP.delete('/content-admin-remove', {data: {id: id}})
            .then(response => {
              console.log('content-admin-remove:', response)
              this.toastStore.message = `<div class="alert alert-success" role="alert">
                                            ${this.$t('content.deleted', {title: `<strong>${title}</strong>`})}
                                        </div>`
              this.fetchItems()
            })
            .catch(err => {
              console.log('content-admin-remove:', err)
              this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                            ${this.$t('content.deleteError', {title: `<strong>${title}</strong>`})}
                                        </div>`
            })
            .then(() => {
              this.tst.show()
            })
      }
    },
  },
}
</script>