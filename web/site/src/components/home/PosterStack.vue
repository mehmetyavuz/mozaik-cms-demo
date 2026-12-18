<template>
  <div v-if="list.length > 0" class="posters">
    <div class="section-head">
      <div>
        <span class="eyebrow">{{ t('one cikanlar') }}</span>
        <h2>{{ t(title) }}</h2>
      </div>
    </div>
    <div class="deck" @click="next">
      <a v-for="(item, index) in list" :key="title + '-' + index" ref="cards" class="poster"
         :href="item.link" target="_blank" rel="noopener" :style="{zIndex: z(index)}"
         @click="guard($event, index)">
        <img :src="source + item.imageUrl" :alt="item.title">
      </a>
    </div>
    <p class="caption">
      <b>{{ list[top].title }}</b>
      <span v-if="list[top].startDate"> · {{ dates(list[top].startDate, list[top].finishDate) }}</span>
    </p>
  </div>
</template>

<script setup>
import {nextTick, ref, watch} from "vue";
import {useI18n} from "vue-i18n"
import {useCommonStore} from "@/stores/common";
import {animate, reducedMotion} from "@/helpers/motion";

const props = defineProps({list: {type: Array, default: () => []}, title: String})
const {t, locale} = useI18n()
const source = useCommonStore().sourcePath

// Afişler üst üste, yelpaze gibi durur; tıklayınca üstteki arkaya geçer.
const top = ref(0)
const cards = ref([])
const depth = (index) => (index - top.value + props.list.length) % props.list.length
const z = (index) => props.list.length - depth(index)

function layout(animated) {
  cards.value.forEach((card, index) => {
    const d = depth(index)
    const to = {rotate: d * 5, translateX: d * 22, translateY: d * 6, scale: 1 - d * .05}
    if (animated && !reducedMotion()) animate(card, {...to, duration: 700, ease: 'outElastic(1, .7)'})
    else card.style.transform = `translateX(${to.translateX}px) translateY(${to.translateY}px) rotate(${to.rotate}deg) scale(${to.scale})`
  })
}

const next = () => {
  top.value = (top.value + 1) % props.list.length
  layout(true)
}

// Üstteki afiş bağlantısına gider; alttakilere tıklamak yalnızca sırayı çevirir.
const guard = (event, index) => {
  if (index === top.value) event.stopPropagation()
  else event.preventDefault()
}

watch(() => props.list.length, async () => {
  await nextTick()
  layout(false)
}, {immediate: true})

const dates = (start, end) => {
  const fmt = (d, opts) => new Date(d).toLocaleDateString(locale.value, opts)
  return fmt(start, {day: 'numeric', month: 'short'}) + ' – ' + fmt(end, {day: 'numeric', month: 'short', year: 'numeric'})
}
</script>

<style scoped>
.deck { position: relative; aspect-ratio: 5 / 7; max-width: 15rem; margin: 0 2.5rem 1rem 0; cursor: pointer; }
.poster { position: absolute; inset: 0; border-radius: var(--radius); overflow: hidden; border: 1.5px solid var(--ink); background: var(--paper); transform-origin: bottom left; box-shadow: 0 10px 30px rgba(20, 18, 31, .18); }
.poster img { width: 100%; height: 100%; object-fit: cover; display: block; }
.caption { margin: 1.25rem 0 0; color: var(--muted); }
.caption b { color: var(--ink); }
</style>
