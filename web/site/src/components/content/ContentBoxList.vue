<template>
  <div class="row align-items-center">
    <div class="col-10">
      <h4>{{ t(title) }}</h4>
    </div>
    <div class="col-2">
      <router-link class="btn btn-sm" :to="{name:'content-list', params:{category: category}}">
        {{ t('tumu') }}
      </router-link>
    </div>
  </div>
  <hr class="border border-primary border-1 opacity-75 my-1">
  <div class="list-group list-group-flush">
    <a v-for="(n, index) in list" :key="title + '-' + index"
       :href="n.link.indexOf('.') > 0 ? n.link : '/' + $i18n.locale + '/icerik/' + n.link"
       :target="n.link.indexOf('.') > 0 ? 'blank' : ''"
       class="list-group-item list-group-item-action py-3" aria-current="true">
      <div class="row align-items-center">
        <div
            class="col-2 text-center p-1 border border-2 border-top-0 border-start-0 border-bottom-0 border-primary rounded-pill">
          <small v-html="getShortDate(n.publishDate)" class="text-primary"></small>
        </div>
        <div class="col-10">
          <p class="mb-1">{{ n.title }}</p>
        </div>
      </div>
    </a>
  </div>
</template>

<script>
import i18n from "@/lang/i18n";
import {useI18n} from "vue-i18n";
import {useCommonStore} from "@/stores/common";

export default {
  props: {
    list: Array,
    category: Number
  },
  setup() {
    const {t} = useI18n()
    return {t}
  },
  computed: {
    title() {
      const commonStore = useCommonStore()
      return commonStore.categoriesPlural[this.category]
    }
  },
  methods: {
    getShortDate(date) {
      const d = new Date(date)
      const shortDate = {day: d.getDate(), month: d.toLocaleString(i18n.global.locale, {month: 'short'})}
      return `${shortDate.day}<br>${shortDate.month}`
    }
  },
}
</script>