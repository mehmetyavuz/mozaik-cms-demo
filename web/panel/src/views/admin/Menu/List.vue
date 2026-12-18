<template>

  <TableTop @create="$router.push({name: 'menu-create'})"
            @change-order="changeOrder"
            @save-order="saveOrder"
            @cancel-order="cancelOrder"
            @switch-lang="switchLang"
            :sortable="true"
            :itemsLength="items.length"
            :selectedLang="selectedLang"
            :sorting="sorting"></TableTop>

  <div class="row">
    <div class="col-12">
      <div v-if="items.length > 0" class="mz-tree">
        <RecursiveTable :items="items" :sortable="sorting" @delete-item="remove"
                        :level="0"></RecursiveTable>
      </div>
      <div v-else class="m-5 text-center">
        <div v-if="loading" class="spinner-border" role="status"></div>
        <span v-else class="mz-empty">{{ $t('common.emptyList') }}</span>
      </div>
    </div>
  </div>
</template>

<script>
import {HTTP} from '@/helpers/http'
import {useUserStore} from '@/stores/userStore.js'
import {useToastStore} from '@/stores/toast.js'
import {Toast} from 'bootstrap'
import RecursiveTable from "./RecursiveTable.vue"
import {useMenuStore} from "@/stores/menuStore"
import TableTop from "@/components/TableTop.vue"


export default {
  props: ['initialLang'],
  components: {TableTop, RecursiveTable},
  setup() {
    const toastStore = useToastStore()
    const toast = document.getElementById("toastPublic")
    const tst = Toast.getOrCreateInstance(toast)

    return {toastStore, tst}
  },
  data() {
    return {
      items: [],
      itemsBeforeSort: [],
      sorting: false,
      selectedLang: 'tr',
      loading: false
    }
  },
  mounted() {
    this.fetchMenu()
  },
  methods: {
    switchLang() {
      this.selectedLang = this.selectedLang === 'tr' ? 'en' : 'tr'
      this.fetchMenu()
    },
    changeOrder() {
      this.itemsBeforeSort = [...this.items]
      this.sorting = true
    },
    cancelOrder() {
      this.items = [...this.itemsBeforeSort]
      this.sorting = false
    },
    saveOrder() {
      this.loading = true
      const orderedMenu = this.getFlattenMenuList(this.items, ["parentId", "order"])
      HTTP.put('/menu-admin-update-order', orderedMenu)
          .then(response => {
            console.log('menu-admin-update-order:', response)
            this.toastStore.message = `<div class="alert alert-success" role="alert">
                                    ${this.$t('common.updated')}
                                </div>`

            this.fetchMenu()
          })
          .catch(err => {
            console.log('menu-admin-update-order:', err)
            this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                ${this.$t('common.saveError')}
                                </div>`
          })
          .then(() => {
            this.tst.show()
            this.sorting = false
            this.loading = false
          })
    },
    fetchMenu() {
      this.loading = true
      const userStore = useUserStore()
      HTTP.get('/menu-admin-get', {params: {domain: userStore.user.domain, lang: this.selectedLang}})
          .then(response => {
            this.items = response.data
            const menuStore = useMenuStore()
            menuStore.menu = this.getFlattenMenuList(response.data, ["title"])
          })
          .catch(err => {
            console.log('menu-admin-get :', err)

            this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                   ${this.$t('common.fetchError')}
                                        </div>`
            this.tst.show()
          })
          .then(() => {
            this.loading = false
          })
    },
    remove({id, title}) {
      const confirmed = confirm(this.$t('menu.confirmDelete', {title}))
      console.log(`remove ${id} ${confirmed}`)
      if (confirmed) {

        HTTP.delete('/menu-admin-remove', {data: {id: id}})
            .then(response => {
              console.log('menu-admin-remove:', response)
              this.toastStore.message = `<div class="alert alert-success" role="alert">
                                            ${this.$t('menu.deleted', {title: `<strong>${title}</strong>`})}
                                        </div>`
              this.fetchMenu()
            })
            .catch(err => {
              console.log('menu-admin-remove:', err)
              this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                            ${this.$t('menu.deleteError', {title: `<strong>${title}</strong>`})}
                                        </div>`
            })
            .then(() => {
              this.tst.show()
            })
      }
    },
    getFlattenMenuList(list, include = []) {
      const result = []
      const flatten = (obj, level, parentId = 0) => {
        for (let i = 0; i < obj.length; i++) {
          const data = obj[i]
          result.push({
            id: data.id
          })
          if (include.includes("title")) {
            result[result.length - 1].title = "-".repeat(level) + ' ' + data.title
          }
          if (include.includes("parentId")) {
            result[result.length - 1].parentId = parentId
          }
          if (include.includes("order")) {
            result[result.length - 1].order = i
          }

          if (data.children.length > 0) {
            flatten(data.children, level + 1, data.id)
          }
        }
      }
      flatten(list, 0)
      return result
    }
  },
}
</script>