<template>

  <td :colspan="colspan">
    <div class="text-center my-5">
      <div v-if="loading" class="spinner-border" role="status">
        <span class="visually-hidden">{{ $t('common.loading') }}</span>
      </div>
      <div v-else-if="isEmpty" class="mz-empty">
        {{ $t('common.emptyList') }}
      </div>
    </div>
  </td>
</template>

<script>
export default {
  name: "TableLoading",
  props: ['colspan', 'isEmpty', 'loading']
}
</script>
