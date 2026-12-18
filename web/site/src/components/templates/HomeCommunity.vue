<template>
  <!-- Topluluk: duyurular önde, etkinlikler yanında; haberler altta -->
  <section class="section">
    <div class="wrap layout">
      <DateList class="main" :category="3" :list="byCategory(3)"></DateList>
      <aside v-reveal>
        <div class="sticky">
          <DateList :category="2" :list="byCategory(2)"></DateList>
        </div>
      </aside>
    </div>
  </section>

  <section v-if="byCategory(1).length" class="section band">
    <div class="wrap">
      <div class="section-head">
        <div>
          <span class="eyebrow">{{ t('son haberler') }}</span>
          <h2>{{ t('haberler') }}</h2>
        </div>
      </div>
      <div class="grid" v-reveal.children>
        <NewsCard v-for="(item, index) in byCategory(1)" :key="'news-' + index" :item="item"></NewsCard>
      </div>
    </div>
  </section>
</template>

<script setup>
import {useI18n} from "vue-i18n";
import DateList from "@/components/home/DateList.vue";
import NewsCard from "@/components/home/NewsCard.vue";

const props = defineProps(['pageData'])
const {t} = useI18n()

const byCategory = (category) => (props.pageData.contents || []).filter(content => content.category === category)
</script>

<style scoped>
.layout { display: grid; grid-template-columns: 1.4fr 1fr; gap: clamp(2rem, 5vw, 4rem); align-items: start; }
.sticky { position: sticky; top: 6.5rem; background: var(--paper); border: 1.5px solid var(--ink); border-radius: var(--radius); padding: 1.5rem; box-shadow: 8px 8px 0 var(--accent); }
.band { background: var(--accent-soft); border-block: 1.5px solid var(--ink); }
.grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(17rem, 1fr)); gap: 1.5rem; }
@media (max-width: 860px) { .layout { grid-template-columns: 1fr; } .sticky { position: static; } }
</style>
