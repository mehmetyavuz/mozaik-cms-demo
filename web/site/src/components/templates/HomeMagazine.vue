<template>
  <!-- Yayın: manşet haberi ve kategori satırları -->
  <section v-if="lead" class="section">
    <div class="wrap">
      <span class="eyebrow">{{ t('manset') }}</span>
      <div class="lead" v-reveal>
        <NewsCard :item="lead" large></NewsCard>
      </div>
    </div>
  </section>

  <section v-for="(row, index) in pageData.rows" :key="'row-' + index" class="section row-section">
    <div class="wrap">
      <div class="section-head">
        <h2>{{ sectionTitle(row) }}</h2>
        <span class="count">{{ String(index + 1).padStart(2, '0') }}</span>
      </div>
      <div class="grid" v-reveal.children>
        <NewsCard v-for="(item, i) in row.news" :key="'item-' + index + '-' + i" :item="item"></NewsCard>
      </div>
    </div>
  </section>
</template>

<script setup>
import {computed} from "vue";
import {useI18n} from "vue-i18n";
import {useCommonStore} from "@/stores/common";
import NewsCard from "@/components/home/NewsCard.vue";

const props = defineProps(['pageData'])
const {t} = useI18n()

// Bölüm adı arayüz dilinde gösterilir; bilinmeyen kategoride API'nin adı kullanılır.
const categoryKeys = useCommonStore().categoriesPlural
const sectionTitle = (row) => categoryKeys[row.categoryId] ? t(categoryKeys[row.categoryId]) : row.category

// Manşet: tüm kategoriler içindeki en yeni haber
const lead = computed(() => (props.pageData.rows || [])
    .flatMap(row => row.news)
    .sort((a, b) => new Date(b.publishDate) - new Date(a.publishDate))[0])
</script>

<style scoped>
.lead { margin-top: 1.25rem; max-width: 60rem; }
.row-section { padding-top: 0; }
.section-head { border-top: 1.5px solid var(--ink); padding-top: 1.25rem; }
.count { font-family: var(--display); font-weight: 800; font-size: 2rem; color: var(--accent); }
.grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(17rem, 1fr)); gap: 1.5rem; }
</style>
