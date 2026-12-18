<template>
  <!-- Vitrin: görsel ağırlıklı mozaik; ilk haber büyük kart -->
  <section v-if="news.length" class="section">
    <div class="wrap">
      <div class="section-head">
        <div>
          <span class="eyebrow">{{ t('one cikanlar') }}</span>
          <h2>{{ t('haberler') }}</h2>
        </div>
        <router-link class="pill small" :to="{name: 'content-list', params: {lang: $i18n.locale, category: 1}}">
          {{ t('tumu') }} <span class="arrow">→</span>
        </router-link>
      </div>
      <div class="mosaic" v-reveal.children>
        <NewsCard v-for="(item, index) in news" :key="'news-' + index" :item="item" :large="index === 0"
                  :class="{wide: index === 0}"></NewsCard>
      </div>
    </div>
  </section>

  <section class="section band">
    <div class="wrap lists">
      <DateList :category="2" :list="byCategory(2)"></DateList>
      <DateList :category="3" :list="byCategory(3)"></DateList>
    </div>
  </section>
</template>

<script setup>
import {computed} from "vue";
import {useI18n} from "vue-i18n";
import DateList from "@/components/home/DateList.vue";
import NewsCard from "@/components/home/NewsCard.vue";

const props = defineProps(['pageData'])
const {t} = useI18n()

const byCategory = (category) => (props.pageData.contents || []).filter(content => content.category === category)
const news = computed(() => byCategory(1).slice(0, 5))
</script>

<style scoped>
.mosaic { display: grid; grid-template-columns: repeat(4, 1fr); gap: 1.5rem; }
.mosaic > * { grid-column: span 1; }
.mosaic > .wide { grid-column: span 2; grid-row: span 2; }
.band { background: var(--accent-soft); border-block: 1.5px solid var(--ink); }
.lists { display: grid; grid-template-columns: repeat(auto-fit, minmax(20rem, 1fr)); gap: clamp(2rem, 5vw, 4rem); }
@media (max-width: 1100px) { .mosaic { grid-template-columns: repeat(2, 1fr); } }
@media (max-width: 600px) { .mosaic { grid-template-columns: 1fr; } .mosaic > .wide { grid-column: span 1; } }
</style>
