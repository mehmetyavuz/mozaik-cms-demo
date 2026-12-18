<template>
  <div class="row align-items-center">
    <div class="col-10">
      <h4>{{ t('haberler') }}</h4>
    </div>
    <div class="col-2 text-end">
      <a class="btn" target="_blank"
         :href="commonStore.newsLink($route.params.lang + '/liste/1')">
        {{ t('tumu') }}
      </a>
    </div>
  </div>
  <hr class="border border-primary border-1 opacity-75 my-1">
  <div class="row row-cols-1 row-cols-md-3 g-4">
    <div v-for="(n, index) in list" :key="n.title + '-' + index"
         class="col" aria-current="true">

      <div class="card h-100">
        <img v-if="n.image !== null" :src="commonStore.sourcePath + n.image"
             class="card-img-top" :alt="n.title">
        <div class="card-body">
          <h5 class="card-title">{{ n.title }}</h5>
          <!--              <p class="card-text">This is a longer card with supporting text below as a natural lead-in to additional content. This content is a little bit longer.</p>-->
          <a :href="getLink(n.link)"
             target="blank" class="card-link">
            Detaylar
          </a>
        </div>
        <div class="card-footer">
          <small class="text-muted">{{ getShortDate(n.publishDate) }}</small>
        </div>
      </div>

    </div>
  </div>
</template>

<script>
import i18n from "@/lang/i18n";
import {useI18n} from "vue-i18n";
import {HTTP} from "@/helpers/http-common";
import {useCommonStore} from "@/stores/common";

export default {
  setup() {
    const {t} = useI18n()
    const commonStore = useCommonStore()
    return {t, commonStore}
  },
  data() {
    return {
      list: []
    }
  },
  mounted() {
    const params = {lang: i18n.global.locale, count: 6}
    const getService = 'content-get-news-list'

    HTTP.get(getService, {params: params})
        .then(response => {
          this.list = response.data
        })
        .catch(error => console.log('error ' + getService, error))
  },
  methods: {
    getLink(link) {
      return link.indexOf('.') > 0
          ? link
          : this.commonStore.newsLink(this.$i18n.locale + '/icerik/' + link)
    },
    getShortDate(date) {
      const d = new Date(date)
      const month = d.toLocaleString(this.$i18n.locale, {month: 'long'})
      return `${d.getDate()} ${month} ${d.getFullYear()}`
    }
  },
}
</script>

<style>
img {
  max-height: 40vh;
  object-fit: cover;
}
</style>