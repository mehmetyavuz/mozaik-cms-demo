<template>
  <div class="demo-bar">
    <div class="wrap inner">
      <a class="wordmark" :href="platformUrl('/')" title="Mozaik">
        <span class="tile"></span>mozaik
      </a>
      <span class="note">
        <span class="badge-demo">DEMO</span>
        {{ hasWorkspace ? t('demo.kopya') : t('demo.ornek') }}
      </span>
      <span class="actions">
        <a :href="platformUrl('/')">{{ t('demo.tum siteler') }}</a>
        <a class="edit" :href="platformUrl('/panel/')">{{ t('demo.duzenle') }}</a>
      </span>
    </div>
  </div>
</template>

<script setup>
// Yalnızca demo kurulumunda (VITE_DEMO=true) gösterilir: platforma dönüş ve yönetim paneline geçiş.
import {onMounted, ref} from 'vue'
import {useI18n} from 'vue-i18n'
import {platformUrl} from '@/helpers/platform'
import {HTTP} from '@/helpers/http-common'

const {t} = useI18n()
const hasWorkspace = ref(false)

onMounted(() => {
  HTTP.get('demo/status')
      .then(response => {
        hasWorkspace.value = response.data.hasWorkspace
      })
      .catch(() => {})
})
</script>

<style scoped>
.demo-bar { background: var(--ink); color: var(--cream); font-size: .82rem; }
.inner { display: flex; align-items: center; gap: 1rem; min-height: 2.5rem; flex-wrap: wrap; padding-block: .3rem; }
.wordmark { display: inline-flex; align-items: center; gap: .45rem; font-family: var(--display); font-weight: 800; font-size: 1rem; color: var(--cream); text-decoration: none; }
.tile { width: .85rem; height: .85rem; border-radius: 3px; background: var(--lime); transition: transform .4s; }
.wordmark:hover .tile { transform: rotate(90deg); }
.note { opacity: .85; display: inline-flex; align-items: center; gap: .5rem; }
.badge-demo { background: var(--lime); color: var(--ink); font-weight: 800; font-size: .68rem; letter-spacing: .08em; padding: .1rem .4rem; border-radius: 4px; }
.actions { margin-left: auto; display: inline-flex; gap: 1rem; align-items: center; }
.actions a { color: var(--cream); text-decoration: none; opacity: .85; }
.actions a:hover { opacity: 1; color: var(--lime); }
.actions a.edit { background: var(--lime); color: var(--ink); opacity: 1; font-weight: 700; padding: .2rem .7rem; border-radius: 999px; }
.actions a.edit:hover { color: var(--ink); filter: brightness(1.08); }
</style>
