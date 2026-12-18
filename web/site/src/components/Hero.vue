<template>
  <section v-if="slides.length > 0" class="hero" @mouseenter="pause" @mouseleave="resume">
    <div class="wrap">
      <div class="stage">
        <div class="text">
          <span class="eyebrow">{{ String(current + 1).padStart(2, '0') }} / {{ String(slides.length).padStart(2, '0') }}</span>
          <h1 ref="title" :key="'t-' + current">{{ slides[current].title }}</h1>
          <p ref="caption" :key="'c-' + current" class="caption">{{ slides[current].caption }}</p>
          <a ref="cta" :key="'a-' + current" class="pill solid" :href="slides[current].link">
            {{ t('devamini oku') }} <span class="arrow">→</span>
          </a>
        </div>

        <div class="visual">
          <img v-for="(slide, index) in slides" :key="'img-' + index" ref="images"
               :src="commonStore.sourcePath + slide.imageUrl" :alt="slide.title"
               :class="{active: index === current}">
          <span ref="blob" class="blob"></span>
        </div>
      </div>

      <div class="controls">
        <button v-for="(slide, index) in slides" :key="'dot-' + index" class="dot"
                :class="{active: index === current}" :aria-label="slide.title" @click="go(index)">
          <span class="fill" :style="index === current ? {animationDuration: interval + 'ms', animationPlayState: paused ? 'paused' : 'running'} : null"></span>
        </button>
        <span class="spacer"></span>
        <button class="nav-btn" :aria-label="$t('onceki')" @click="go(current - 1)">←</button>
        <button class="nav-btn" :aria-label="$t('sonraki')" @click="go(current + 1)">→</button>
      </div>
    </div>
  </section>
</template>

<script setup>
import {nextTick, onBeforeUnmount, onMounted, ref} from "vue";
import {useI18n} from "vue-i18n";
import {useCommonStore} from "@/stores/common"
import {useSiteStore} from "@/stores/site";
import {HTTP} from "@/helpers/http-common";
import {animate, reducedMotion, riseWords} from "@/helpers/motion";

const {t, locale} = useI18n()
const commonStore = useCommonStore()

const interval = 6500
const slides = ref([])
const current = ref(0)
const paused = ref(false)
const title = ref(null)
const caption = ref(null)
const cta = ref(null)
const images = ref([])
const blob = ref(null)
let timer = null

// Her geçişte başlık sözcük sözcük yükselir, görsel hafifçe yakınlaşarak gelir.
async function enter() {
  await nextTick()
  if (reducedMotion()) return
  if (title.value) riseWords(title.value)
  animate([caption.value, cta.value].filter(Boolean), {opacity: [0, 1], translateY: [24, 0], duration: 800, delay: (_, i) => 350 + i * 120, ease: 'outExpo'})
  const image = images.value[current.value]
  if (image) animate(image, {scale: [1.12, 1], duration: 1600, ease: 'outExpo'})
  if (blob.value) animate(blob.value, {rotate: '+=90', scale: [.9, 1], duration: 1400, ease: 'outElastic(1, .6)'})
}

function go(index) {
  current.value = (index + slides.value.length) % slides.value.length
  enter()
  schedule()
}

function schedule() {
  clearTimeout(timer)
  if (slides.value.length > 1 && !paused.value && !reducedMotion()) {
    timer = setTimeout(() => go(current.value + 1), interval)
  }
}

const pause = () => {
  paused.value = true
  clearTimeout(timer)
}
const resume = () => {
  paused.value = false
  schedule()
}

onMounted(() => {
  const siteStore = useSiteStore()
  HTTP.get('/slider-get', {params: {domain: siteStore.site.domain, lang: locale.value}})
      .then(response => {
        slides.value = response.data
        enter()
        schedule()
      })
      .catch(err => console.log('error slider-get:', err))
})

onBeforeUnmount(() => clearTimeout(timer))
</script>

<style scoped>
.hero { padding: clamp(1.5rem, 4vw, 3rem) 0 1rem; overflow: hidden; }
.stage { display: grid; grid-template-columns: 1.05fr 1fr; gap: clamp(1.5rem, 4vw, 4rem); align-items: center; }
h1 { font-size: clamp(2.4rem, 5.6vw, 5rem); margin: 1.2rem 0; min-height: 2.2em; }
.caption { font-size: clamp(1.05rem, 1.6vw, 1.3rem); color: var(--muted); max-width: 32rem; margin-bottom: 2rem; }

.visual { position: relative; aspect-ratio: 5 / 4; border-radius: calc(var(--radius) * 1.6); overflow: hidden; border: 1.5px solid var(--ink); box-shadow: 12px 12px 0 var(--accent); background: var(--ink); }
.visual img { position: absolute; inset: 0; width: 100%; height: 100%; object-fit: cover; opacity: 0; transition: opacity .9s ease; }
.visual img.active { opacity: 1; }
.blob { position: absolute; right: -8%; bottom: -10%; width: 38%; aspect-ratio: 1; border-radius: 36% 64% 58% 42% / 45% 40% 60% 55%; background: var(--lime); mix-blend-mode: multiply; opacity: .9; }

.controls { display: flex; align-items: center; gap: .6rem; margin-top: 2rem; }
.dot { width: 3.2rem; height: .5rem; border-radius: 999px; border: 0; background: var(--line); padding: 0; overflow: hidden; cursor: pointer; }
.dot .fill { display: block; height: 100%; width: 0; background: var(--ink); }
.dot.active .fill { animation: fill linear forwards; }
@keyframes fill { from { width: 0 } to { width: 100% } }
.spacer { flex: 1; }
.nav-btn { width: 3rem; height: 3rem; border-radius: 50%; border: 1.5px solid var(--ink); background: var(--paper); font-size: 1.2rem; transition: background .2s, color .2s, transform .2s; }
.nav-btn:hover { background: var(--ink); color: var(--cream); transform: scale(1.08); }

@media (max-width: 860px) {
  .stage { grid-template-columns: 1fr; }
  .visual { order: -1; aspect-ratio: 16 / 10; box-shadow: 8px 8px 0 var(--accent); }
  h1 { min-height: 0; }
}
@media (prefers-reduced-motion: reduce) {
  .dot.active .fill { animation: none; width: 100%; }
}
</style>
