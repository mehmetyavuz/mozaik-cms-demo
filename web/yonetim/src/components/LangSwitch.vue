<template>
  <div class="mz-lang" role="group" :aria-label="$t('lang.switch')">
    <button v-for="code in locales" :key="code" type="button"
            :class="{active: code === $i18n.locale}"
            :aria-pressed="code === $i18n.locale ? 'true' : 'false'"
            :title="$t('lang.' + code)"
            @click="setLocale(code)">{{ code.toUpperCase() }}</button>
  </div>
</template>

<script setup>
import {LOCALES as locales, setLocale} from '@/lang/i18n'
</script>
