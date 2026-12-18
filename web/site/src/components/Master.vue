<template>
  <router-view v-if="$route.name === 'landing'"></router-view>

  <template v-else>
    <DemoBar v-if="isDemo"></DemoBar>
    <SiteHeader></SiteHeader>

    <main>
      <Hero v-if="isSiteExists && $route.name === 'home'"></Hero>
      <PageTitle v-if="isSiteExists && $route.name !== 'home' && $route.name !== 'notFound'"></PageTitle>
      <router-view :key="$route.fullPath"></router-view>
    </main>

    <SiteFooter v-if="isSiteExists"></SiteFooter>
  </template>
</template>

<script setup>
import {computed} from "vue";
import {useSiteStore} from "@/stores/site";
import DemoBar from "@/components/structure/DemoBar.vue";
import SiteHeader from "@/components/structure/SiteHeader.vue";
import SiteFooter from "@/components/structure/SiteFooter.vue";
import PageTitle from "@/components/structure/PageTitle.vue";
import Hero from "@/components/Hero.vue";

const isDemo = import.meta.env.VITE_DEMO === 'true'

const siteStore = useSiteStore()
const isSiteExists = computed(() => siteStore.site.hasOwnProperty('template'))
</script>
