<template>
  <a class="card-x news" :class="{large}" :href="href" :target="target">
    <span class="media">
      <img v-if="image" :src="commonStore.sourcePath + image" :alt="item.title" loading="lazy">
      <span v-else class="placeholder">{{ item.title.charAt(0) }}</span>
    </span>
    <span class="body">
      <small>{{ commonStore.getDateString(item.publishDate) }}</small>
      <h3>{{ item.title }}</h3>
      <span class="more">{{ t('devamini oku') }} <span class="arrow">→</span></span>
    </span>
  </a>
</template>

<script setup>
import {computed} from "vue";
import {useI18n} from "vue-i18n";
import {useCommonStore} from "@/stores/common";
import {contentHref, isExternal} from "@/helpers/site";

const props = defineProps({item: Object, large: Boolean})
const {t, locale} = useI18n()
const commonStore = useCommonStore()

// API uç noktasına göre görsel "image" ya da "imageUrl" alanında gelir
const image = computed(() => props.item.image || props.item.imageUrl)
const href = computed(() => contentHref(props.item.link, locale.value))
const target = computed(() => isExternal(props.item.link) ? '_blank' : null)
</script>

<style scoped>
.news { display: flex; flex-direction: column; height: 100%; }
.media { display: block; aspect-ratio: 3 / 2; overflow: hidden; border-bottom: 1.5px solid var(--ink); background: var(--accent-soft); }
.media img { width: 100%; height: 100%; object-fit: cover; transition: transform .8s cubic-bezier(.2, .8, .2, 1); }
.news:hover .media img { transform: scale(1.08) rotate(.6deg); }
.placeholder { display: grid; place-items: center; width: 100%; height: 100%; font-family: var(--display); font-weight: 800; font-size: 5rem; color: var(--accent); }
.body { display: flex; flex-direction: column; gap: .6rem; padding: 1.25rem; flex: 1; }
small { color: var(--muted); font-size: .78rem; letter-spacing: .06em; text-transform: uppercase; }
h3 { font-size: 1.3rem; margin: 0; flex: 1; }
.more { font-weight: 650; font-size: .9rem; }
.large h3 { font-size: clamp(1.6rem, 3vw, 2.6rem); }
.large .media { aspect-ratio: 16 / 9; }
</style>
