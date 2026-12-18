<template>
  <!-- Kurumsal: duyuru ve etkinlik listeleri, afiş desteleri, haber ızgarası, sayaçlar, hızlı erişim şeridi -->
  <section class="section">
    <div class="wrap lists">
      <DateList :category="3" :list="byCategory(3)"></DateList>
      <DateList :category="2" :list="byCategory(2)"></DateList>
    </div>
  </section>

  <section v-if="hasPosters" class="section band">
    <div class="wrap posters">
      <PosterStack title="kampanyalar" :list="pageData.campaigns || []"></PosterStack>
      <PosterStack title="yayinlar" :list="pageData.publications || []"></PosterStack>
    </div>
  </section>

  <section v-if="news.length" class="section">
    <div class="wrap">
      <div class="section-head">
        <div>
          <span class="eyebrow">{{ t('son haberler') }}</span>
          <h2>{{ t('haberler') }}</h2>
        </div>
        <router-link class="pill small" :to="{name: 'content-list', params: {lang: $i18n.locale, category: 1}}">
          {{ t('tumu') }} <span class="arrow">→</span>
        </router-link>
      </div>
      <div class="news-grid" v-reveal.children>
        <NewsCard v-for="(item, index) in news" :key="'news-' + index" :item="item"></NewsCard>
      </div>
    </div>
  </section>

  <Numbers :list="pageData.numbers"></Numbers>
  <Marquee :list="pageData.services"></Marquee>
</template>

<script setup>
import {computed, onMounted, ref} from "vue";
import {useI18n} from "vue-i18n";
import {useSiteStore} from "@/stores/site";
import {HTTP} from "@/helpers/http-common";
import DateList from "@/components/home/DateList.vue";
import NewsCard from "@/components/home/NewsCard.vue";
import PosterStack from "@/components/home/PosterStack.vue";
import Numbers from "@/components/home/Numbers.vue";
import Marquee from "@/components/home/Marquee.vue";

const props = defineProps(['pageData'])
const {t, locale} = useI18n()

const byCategory = (category) => (props.pageData.contents || []).filter(content => content.category === category)
const hasPosters = computed(() => (props.pageData.campaigns || []).length + (props.pageData.publications || []).length > 0)

const news = ref([])
onMounted(() => {
  HTTP.get('content-get-news-list', {params: {domain: useSiteStore().site.domain, lang: locale.value, count: 6}})
      .then(response => {
        news.value = response.data
      })
      .catch(error => console.log('content-get-news-list', error))
})
</script>

<style scoped>
.lists { display: grid; grid-template-columns: repeat(auto-fit, minmax(20rem, 1fr)); gap: clamp(2rem, 5vw, 4rem); }
.band { background: var(--accent-soft); border-block: 1.5px solid var(--ink); }
.posters { display: grid; grid-template-columns: repeat(auto-fit, minmax(18rem, 1fr)); gap: 3rem; }
.news-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(17rem, 1fr)); gap: 1.5rem; }
</style>
