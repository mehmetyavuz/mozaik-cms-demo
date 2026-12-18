<template>
  <NavBar></NavBar>

  <main class="container mz-main">
    <router-view></router-view>
  </main>
</template>

<script setup>
import NavBar from '@/components/NavBar.vue'
</script>

<style>
/* Platform yönetiminin vurgu rengi Mozaik'in kendi rengidir (kiracı renkleri yalnızca site satırlarında görünür) */
html:root {
  --accent: #c6f24e;
  --accent-ink: #14121f;
}
</style>
