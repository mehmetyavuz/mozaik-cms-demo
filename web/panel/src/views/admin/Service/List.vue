<template>

  <TableTop @create="$router.push({name: 'service-create'})"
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
      <table class="table table-striped">
        <thead>
        <tr>
          <th>{{ $t('common.image') }}</th>
          <th>{{ $t('common.link') }}</th>
          <th class="text-center">{{ $t('common.isPublished') }}</th>
          <th class="text-center">{{ $t('common.edit') }}</th>
        </tr>
        </thead>

        <draggable v-if="items.length > 0"
                   v-model="items"
                   tag="tbody" item-key="title"
                   ghost-class="ghost"
                   :sort="sorting"
                   @end="sortEnd">
          <template #item="{ element }">
            <tr :class="{ 'table-danger': !element.isPublished, 'sorting': sorting }"
                class="align-middle table-success">
              <td>
                <!--                <i v-if="sorting" class="bi bi-grip-horizontal mx-3 fs-5"></i>-->
                <i v-if="sorting" class="bi bi-arrows-expand mx-3 fs-5"></i>
                <img class="ms-2" :src="sourcePath + element.imageUrl" style="max-height: 200px; max-width: 150px;">
              </td>
              <td>
                <a v-if="element.link !== '#'" :href="element.link" target="_blank" rel="noopener noreferrer">
                  {{ element.link }}
                </a>
                <span v-else>-</span>
              </td>
              <td class="text-center">{{ element.isPublished ? $t('common.yes') : $t('common.no') }}</td>
              <td class="text-center">

                <edit-remove-buttons :element="element"
                                     :sorting="sorting"
                                     @edit="edit"
                                     @remove="remove"></edit-remove-buttons>
              </td>
            </tr>
          </template>
        </draggable>
        <tbody v-else>
        <tr>
          <table-loading :colspan="4" :isEmpty="items.length < 1" :loading="loading"></table-loading>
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
import {useCommonStore} from "@/stores/common.js";
import draggable from "vuedraggable";
import EditRemoveButtons from "@/components/EditRemoveButtons.vue";
import TableTop from "@/components/TableTop.vue";
import TableLoading from "@/components/TableLoading.vue";

export default {
  props: ['initialLang'],
  components: {TableLoading, TableTop, EditRemoveButtons, draggable},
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
      allItems: [],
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
    this.fetchData()
  },
  methods: {
    fetchData() {
      this.loading = true
      const userStore = useUserStore()
      HTTP.get('/service-admin-get', {params: {domain: userStore.user.domain}})
          .then(response => {
            console.log('service-admin-get:', response)
            this.allItems = response.data
            this.items = response.data.filter(r => r.lang === this.selectedLang)
          })
          .catch(err => {
            console.log('service-admin-get :', err)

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

      HTTP.put('/service-admin-update-order', postData)
          .then(response => {
            console.log('service-admin-update-order:', response)
            this.toastStore.message = `<div class="alert alert-success" role="alert">
                                    ${this.$t('common.orderSaved')}
                                </div>`

            this.fetchData()

          })
          .catch(err => {
            console.log('service-admin-update-order:', err)
            this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                ${this.$t('common.orderSaveError')}
                                </div>`
          })
          .then(() => {
            this.tst.show()
            this.loading = false
            this.sorting = false
          })
    },
    edit(item) {
      const commonStore = useCommonStore()
      commonStore.selected = item
      this.$router.push({name: 'service-edit'})
    },
    remove({id}) {
      const confirmed = confirm(this.$t('service.confirmDelete'))
      console.log(`remove ${id} ${confirmed}`)
      if (confirmed) {

        HTTP.delete('/service-admin-remove', {data: {id: id}})
            .then(response => {
              console.log('service-admin-remove:', response)

              this.toastStore.message = `<div class="alert alert-success" role="alert">
                                            ${this.$t('service.deleted')}
                                        </div>`

              this.fetchData()
            })
            .catch(err => {
              console.log('service-admin-remove:', err)
              this.toastStore.message = `<div class="alert alert-danger" role="alert">
                                            ${this.$t('service.deleteError')}
                                        </div>`
            })
            .then(() => {
              this.tst.show()
            })
      }
    }
  },
}
</script>