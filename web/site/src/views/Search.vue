<template>
  <div class="wrap section">

    <div class="row mb-3 justify-content-end">
      <div class="col-12 col-md-6">
        <div class="d-flex">
          <input class="form-control me-2" type="search"
                 placeholder="..." aria-label="Search"
                 v-model="queryText">
          <button :disabled="queryText.length < 2" class="btn btn-outline-success d-flex"
                  @click="getPage()">
            <em class="bi bi-search me-2"></em> {{ t('ara') }}
          </button>
        </div>
      </div>
    </div>

    <div class="card mb-4">
      <ul class="list-group list-group-flush">

        <li v-if="!loading && list.length > 0" v-for="(item, index) in list" :key="'item-'+index"
            class="list-group-item">
          <div class="m-2">
            <h5>
              {{ item.title }}
            </h5>
            <div>
              {{ item.body }}
            </div>
            <div class="small">
              <a :href="item.link">{{ item.link }}</a>
            </div>
          </div>
        </li>

        <li v-else class="list-group-item m-2">
          <loading-list :isEmpty="list.length < 1" :loading="loading"></loading-list>
        </li>

      </ul>
    </div>

    <nav v-if="pageCount > 0" aria-label="Page navigation example">
      <ul class="pagination justify-content-center">
        <li class="page-item" :class="{'disabled': currentPage === 1}">
          <button class="page-link" @click="getPage(currentPage - 1)" aria-label="Previous">
            <span aria-hidden="true">&laquo;</span>
          </button>
        </li>

        <li v-for="i in pageCount" :key="'paging' + i" class="page-item">
          <button class="page-link" @click="getPage(i)"
                  :class="{'active': i === currentPage}">
            {{ i }}
          </button>
        </li>

        <li class="page-item" :class="{'disabled': currentPage === pageCount}">
          <button class="page-link" @click="getPage(currentPage + 1)" aria-label="Next">
            <span aria-hidden="true">&raquo;</span>
          </button>
        </li>
      </ul>
    </nav>

  </div>

</template>

<script>
import {HTTP} from "@/helpers/http-common";
import {useI18n} from "vue-i18n";
import LoadingList from "@/components/LoadingList.vue";
import {useBreadcrumbStore} from "@/stores/breadcrumb";
import {useSiteStore} from "@/stores/site";
import {useHead} from "@vueuse/head";

export default {
  name: "Search",
  components: {LoadingList},
  props: ['query'],
  data() {
    return {
      queryText: '',
      list: [],
      loading: false,
      currentPage: 1,
      count: 10,
      total: 0,
    }
  },
  setup(props) {
    const {t} = useI18n()

    const breadcrumbStore = useBreadcrumbStore()
    breadcrumbStore.title = t('arama sonuclari')

    const siteStore = useSiteStore()
    const title = t('arama sonuclari') + ' | ' + (siteStore.site.name || '')

    const description = t('arama sonuclari')

    useHead({
      title: title,
      meta: [
        {name: 'description', content: description}
      ]
    })

    return {t}
  },
  mounted() {
    this.queryText = this.query
    this.getPage()
  },
  computed: {
    pageCount() {
      return Math.ceil(this.total / this.count)
    }
  },
  methods: {
    getPage(page = this.currentPage) {

      this.loading = true
      this.currentPage = page
      const siteStore = useSiteStore()
      const params = {
        domain: siteStore.site.domain,
        lang: this.$i18n.locale,
        query: this.queryText,
        take: this.count,
        pageIndex: this.currentPage - 1
      }
      const getService = 'content-search'
      HTTP.get(getService, {params: params})
          .then(response => {
            this.list = response.data.searchItems
            this.total = response.data.total
          })
          .catch(error => console.log('error ' + getService, error))
          .then(() => this.loading = false)
    }
  }
}

</script>

<style scoped>

</style>