<template>

  <div class="text-center">
    <div v-if="loading" class="spinner-border" role="status">
      <span class="visually-hidden">{{ $t('yukleniyor') }}</span>
    </div>
    <div v-else-if="isEmpty" class="display-6">
      {{ $t('liste bos') }}
    </div>
  </div>
</template>

<script>
export default {
  name: "LoadingList",
  props: ['isEmpty', 'loading']
}
</script>

<style scoped>

</style>