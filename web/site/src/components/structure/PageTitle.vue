<template>
  <header class="page-title">
    <div class="wrap">
      <router-link class="eyebrow back" :to="'/' + $i18n.locale">{{ siteStore.site.name }}</router-link>
      <h1 ref="heading" :key="title">{{ title }}</h1>
    </div>
  </header>
</template>

<script setup>
import {computed, nextTick, ref, watch} from "vue";
import {useBreadcrumbStore} from '@/stores/breadcrumb'
import {useSiteStore} from "@/stores/site";
import {riseWords} from "@/helpers/motion";

const siteStore = useSiteStore()
const storeBreadcrumb = useBreadcrumbStore()
const title = computed(() => storeBreadcrumb.title)

const heading = ref(null)
watch(title, async () => {
  await nextTick()
  if (heading.value) riseWords(heading.value)
}, {immediate: true})
</script>

<style scoped>
.page-title {
  background: var(--ink);
  color: var(--cream);
  padding: clamp(2.5rem, 7vw, 5rem) 0 clamp(2rem, 5vw, 3.5rem);
  border-bottom: 6px solid var(--accent);
}
.back { color: var(--cream); text-decoration: none; opacity: .8; }
.back:hover { color: var(--accent); opacity: 1; }
h1 { font-size: clamp(2.2rem, 6vw, 4.5rem); margin: .8rem 0 0; min-height: 1.1em; }
</style>
