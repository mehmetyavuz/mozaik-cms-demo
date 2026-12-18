<template>
  <Head>
    <title>{{pageTitle}}</title>
    <meta name="description" :content="description">
  </Head>

  <div class="wrap section">

    <content-page v-if="content.pageType == 1 && content.medias" :content="content"></content-page>
    <content-block v-else-if="content.blocks" :content="content"></content-block>

  </div>
</template>

<script>
import {useRoute} from 'vue-router'
import {HTTP} from '@/helpers/http-common'
import {useBreadcrumbStore} from '@/stores/breadcrumb'
import {useSiteStore} from "@/stores/site"
import {useCommonStore} from "@/stores/common"
import ContentPage from "@/components/content/ContentPage.vue"
import ContentBlock from "@/components/content/ContentBlock.vue"
import {Head} from "@vueuse/head";


export default {
  components: {ContentBlock, ContentPage, Head},
  setup() {
    const commonStore = useCommonStore()
    const siteStore = useSiteStore()
    return {commonStore, siteStore}
  },
  data() {
    return {
      content: {}
    }
  },
  mounted() {
    const breadcrumbStore = useBreadcrumbStore()
    const route = useRoute()

    const params = {
      slug: route.params.slug,
      domain: this.siteStore.site.domain
    }

    HTTP.get('content-get', {params: params})
        .then(response => {
          this.content = response.data
          breadcrumbStore.title = response.data.title
        })
        .catch(error => console.log('error (content-get):', error))
  },
  computed: {
    pageTitle() {
      return [this.content.title, this.siteStore.site.name].filter(Boolean).join(' | ')
    },
    description() {
      if (!this.content.body) return this.content.title
      const div = document.createElement("div")
      div.innerHTML = this.content.body
      return (div.textContent || "").trim().slice(0, 160)
    }
  }
}

</script>