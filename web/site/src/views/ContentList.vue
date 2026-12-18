<template>
  <div class="wrap section">

    <div class="card mb-4">
      <ul class="list-group list-group-flush">

        <li v-if="!loading && list.length > 0" v-for="(item, index) in list" :key="'item-'+index"
            class="list-group-item">
          <div class="m-2">
            <a :href="'/' + this.$i18n.locale + '/icerik/' + item.link">
              {{ item.title }}
            </a>
            <span class="mx-3 text-muted">
              <em>
                {{ commonStore.getDateString(item.publishDate) }}
              </em>
            </span>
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
import i18n from "@/lang/i18n";
import {HTTP} from "@/helpers/http-common";
import {useSiteStore} from "@/stores/site";
import {useCommonStore} from "@/stores/common";
import {useRoute} from "vue-router";
import {useBreadcrumbStore} from "@/stores/breadcrumb";
import {useI18n} from "vue-i18n";
import LoadingList from "@/components/LoadingList.vue";
import {useHead} from "@vueuse/head";

export default {
  name: "ContentList",
  components: {LoadingList},
  props: ['category'],
  data() {
    return {
      list: [],
      loading: false,
      currentPage: 1,
      count: 10,
      total: 0,
    }
  },
  setup() {
    const commonStore = useCommonStore()

    const {t} = useI18n()

    const route = useRoute()
    const breadcrumbStore = useBreadcrumbStore()
    const category = t(commonStore.categoriesPlural[route.params.category])
    breadcrumbStore.title = category

    const siteStore = useSiteStore()
    const title = category
        + ' | ' + (siteStore.site.name || '')

    const description = category

    useHead({
      title: title,
      meta: [
        {name: 'description', content: description}
      ]
    })

    return {commonStore}
  },
  mounted() {
    this.getPage()
  },
  computed: {
    pageCount() {
      return Math.ceil(this.total / this.count)
    }
  },
  methods: {
    getPage(page = this.currentPage) {
      this.currentPage = page

      this.loading = true
      const siteStore = useSiteStore()
      const params = {
        domain: siteStore.site.domain,
        lang: i18n.global.locale,
        category: this.category,
        take: this.count,
        pageIndex: this.currentPage - 1
      }
      const getService = 'content-get-all-items-by-category'
      HTTP.get(getService, {params: params})
          .then(response => {
            this.list = response.data.contentList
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