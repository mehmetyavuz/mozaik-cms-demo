<template>
  <section v-if="list && list.length" class="marquee-section">
    <div class="wrap"><span class="eyebrow">{{ t('hizli erisim') }}</span></div>
    <!-- Liste iki kez basılır: şerit kesintisiz döner. İkinci kopya ekran okuyuculardan gizlidir. -->
    <div class="marquee">
      <div class="track">
        <a v-for="(item, index) in [...list, ...list]" :key="'tile-' + index" class="tile"
           :href="item.link" target="_blank" rel="noopener"
           :aria-hidden="index >= list.length ? 'true' : null" :tabindex="index >= list.length ? -1 : null">
          <img :src="source + item.imageUrl" alt="">
        </a>
      </div>
    </div>
  </section>
</template>

<script setup>
import {useI18n} from "vue-i18n";
import {useCommonStore} from "@/stores/common";

defineProps(['list'])
const {t} = useI18n()
const source = useCommonStore().sourcePath
</script>

<style scoped>
.marquee-section { padding: clamp(2.5rem, 6vw, 4.5rem) 0 0; }
.marquee { overflow: hidden; margin-top: 1.5rem; padding: .75rem 0 1.25rem; mask-image: linear-gradient(90deg, transparent, #000 8%, #000 92%, transparent); }
.track { display: flex; gap: 1.25rem; width: max-content; animation: slide 38s linear infinite; }
.marquee:hover .track, .marquee:focus-within .track { animation-play-state: paused; }
.tile { flex: none; width: 15rem; border-radius: 24px; border: 1.5px solid var(--ink); overflow: hidden; transition: transform .35s cubic-bezier(.2, .8, .2, 1), box-shadow .35s; }
.tile:hover { transform: translateY(-6px) rotate(-2deg); box-shadow: 6px 6px 0 var(--accent); }
.tile img { display: block; width: 100%; }
@keyframes slide { to { transform: translateX(calc(-50% - .625rem)); } }
@media (prefers-reduced-motion: reduce) {
  .track { animation: none; flex-wrap: wrap; width: auto; justify-content: center; }
  .tile[aria-hidden] { display: none; }
}
</style>
