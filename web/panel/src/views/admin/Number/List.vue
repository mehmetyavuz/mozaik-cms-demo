<template>
  <div>
    <TableTop @create="createNumber"
              @change-order="changeOrder"
              @save-order="saveOrder"
              @cancel-order="cancelOrder"
              @switch-lang="switchLang"
              :sortable="true"
              :itemsLength="items.length"
              :selectedLang="selectedLang"
              :sorting="sorting"></TableTop>

    <div class="row">
      <table class="table table-striped">
        <thead>
        <tr>
          <th class="col-7">{{ $t('common.title') }}</th>
          <th class="col-2">{{ $t('number.count') }}</th>
          <th class="col-2 text-center">{{ $t('common.edit') }}</th>
        </tr>
        </thead>
        <draggable v-if="items.length > 0"
                   v-model="items"
                   tag="tbody" item-key="title"
                   ghost-class="ghost"
                   :sort="sorting"
                   @end="sortEnd">
          <template #item="{ element }">
            <tr :class="{ 'sorting': sorting }" class="align-middle">
              <td>
                <i v-if="sorting" class="bi bi-arrows-expand mx-3"></i>
                {{ element.title }}
              </td>
              <td>{{ element.count }}</td>
              <td class="text-center">
                <button @click="edit(element)" class="btn btn-warning" :aria-label="$t('common.edit')" :title="$t('common.edit')"><i class="bi bi-pencil"></i></button>
                <button @click="remove({id: element.id, title: element.title})"
                        class="btn btn-danger ms-1" :aria-label="$t('common.delete')" :title="$t('common.delete')"><i class="bi bi-trash"></i></button>
              </td>
            </tr>
          </template>
        </draggable>
        <tbody v-else>
        <tr>
          <table-loading :colspan="3" :isEmpty="items.length < 1" :loading="loading"></table-loading>
        </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script>
import {Toast} from "bootstrap";
import {HTTP} from '@/helpers/http'
import {useToastStore} from "@/stores/toast";
import {useUserStore} from '@/stores/userStore.js'
import {useCommonStore} from '@/stores/common.js'

import draggable from "vuedraggable";
import TableTop from "@/components/TableTop.vue";
import TableLoading from "@/components/TableLoading.vue";


export default {
  props: ['initialLang'],
  components: {TableLoading, TableTop, draggable},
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
      itemsBeforeSort: [],
      sorting: false,
      loading: false,
      selectedLang: 'tr'
    }
  },
  mounted() {
    if (this.initialLang) {
      this.selectedLang = this.initialLang
    }
    this.fetchItems()
  },
  methods: {
    fetchItems() {
      this.loading = true
      const userStore = useUserStore()
      HTTP.get('/number-admin-getall', {params: {domain: userStore.user.domain, lang: this.selectedLang}})
          .then(response => {
            this.items = response.data
          })
          .catch(err => {
            console.log('number-admin-getall :', err)

            this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                   ${this.$t('common.fetchError')}
                                        </div>`
            this.tst.show()
          })
          .then(() => this.loading = false)
    },
    switchLang() {
      this.selectedLang = this.selectedLang === 'tr' ? 'en' : 'tr'
      this.fetchItems()
    },
    changeOrder() {
      this.itemsBeforeSort = [...this.items]
      this.sorting = true
    },
    cancelOrder() {
      this.items = [...this.itemsBeforeSort]
      this.sorting = false
    },
    sortEnd() {
      this.items.map(item => {
        item.order = this.items.indexOf(item)
        return item
      })
    },
    saveOrder() {
      this.loading = true
      const postData = this.items.map(item => {
        return {id: item.id, order: item.order}
      })

      HTTP.put('/number-admin-update-order', postData)
          .then(response => {
            console.log('number-admin-update-order:', response)
            this.toastStore.message = `<div class="alert alert-success" role="alert">
                                    ${this.$t('common.orderSaved')}
                                </div>`

            this.itemsBeforeSort = [...this.items]
          })
          .catch(err => {
            console.log('number-admin-update-order:', err)
            this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                ${this.$t('common.orderSaveError')}
                                </div>`
          })
          .then(() => {
            this.tst.show()
            this.sorting = false
            this.loading = false
          })
    },
    createNumber() {
      const commonStore = useCommonStore()
      commonStore.selected = null
      this.$router.push({name: 'number-create'})
    },
    edit(item) {
      const commonStore = useCommonStore()
      commonStore.selected = item
      this.$router.push({name: 'number-edit'})
    },
    remove({id, title}) {
      const confirmed = confirm(this.$t('number.confirmDelete', {title}))
      console.log(`remove ${id} ${confirmed}`)
      if (confirmed) {

        HTTP.delete('/number-admin-remove', {data: {id: id}})
            .then(response => {
              console.log('number-admin-remove:', response)
              this.toastStore.message = `<div class="alert alert-success" role="alert">
                                            ${this.$t('number.deleted', {title: `<strong>${title}</strong>`})}
                                        </div>`
              this.fetchItems()
            })
            .catch(err => {
              console.log('number-admin-remove:', err)
              this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                            ${this.$t('number.deleteError', {title: `<strong>${title}</strong>`})}
                                        </div>`
            })
            .then(() => {
              this.tst.show()
            })
      }
    }
  }
}
</script>
