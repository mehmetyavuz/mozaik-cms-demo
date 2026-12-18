<template>
  <div class="date-list">
    <div class="section-head">
      <div>
        <span class="eyebrow">{{ t(category === 2 ? 'takvim' : 'guncel') }}</span>
        <h2>{{ t(title) }}</h2>
      </div>
      <router-link class="pill small" :to="{name: 'content-list', params: {lang: $i18n.locale, category}}">
        {{ t('tumu') }} <span class="arrow">→</span>
      </router-link>
    </div>
    <ul v-reveal.children>
      <li v-for="(item, index) in list" :key="title + '-' + index">
        <a :href="href(item.link)" :target="target(item.link)">
          <span class="date">
            <b>{{ day(item.publishDate) }}</b>
            <small>{{ month(item.publishDate) }}</small>
          </span>
          <span class="title">{{ item.title }}</span>
          <span class="arrow">→</span>
        </a>
      </li>
    </ul>
  </div>
</template>

<script setup>
import {computed} from "vue";
import {useI18n} from "vue-i18n";
import {useCommonStore} from "@/stores/common";
import {contentHref, isExternal} from "@/helpers/site";

const props = defineProps({list: Array, category: Number})
const {t, locale} = useI18n()

const title = computed(() => useCommonStore().categoriesPlural[props.category])
const href = (link) => contentHref(link, locale.value)
const target = (link) => isExternal(link) ? '_blank' : null
const day = (date) => new Date(date).getDate()
const month = (date) => new Date(date).toLocaleString(locale.value, {month: 'short'})
</script>

<style scoped>
ul { list-style: none; margin: 0; padding: 0; border-top: 1.5px solid var(--ink); }
li a { display: grid; grid-template-columns: auto 1fr auto; align-items: center; gap: 1rem; padding: .85rem .25rem; border-bottom: 1px solid var(--line); text-decoration: none; color: var(--ink); transition: background .25s, padding .25s; }
li a:hover { background: var(--accent-soft); padding-inline: .9rem; }
.date { display: grid; place-items: center; width: 3.3rem; height: 3.3rem; border-radius: 14px; border: 1.5px solid var(--ink); background: var(--paper); line-height: 1; transition: background .25s, transform .35s cubic-bezier(.2, .8, .2, 1); }
.date b { font-family: var(--display); font-size: 1.25rem; font-weight: 800; }
.date small { font-size: .65rem; text-transform: uppercase; letter-spacing: .08em; margin-top: -.5rem; }
li a:hover .date { background: var(--accent); color: var(--on-accent); transform: rotate(-6deg); }
.title { font-weight: 600; }
.arrow { opacity: 0; transform: translateX(-8px); transition: opacity .25s, transform .25s; }
li a:hover .arrow { opacity: 1; transform: none; }
</style>
