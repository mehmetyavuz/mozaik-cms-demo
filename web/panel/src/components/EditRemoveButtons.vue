<template>
  <button :disabled="sorting" @click="this.$emit('edit', element)" class="btn btn-warning"
          :aria-label="$t('common.edit')" :title="$t('common.edit')">
    <i class="bi bi-pencil"></i>
  </button>
  <button :disabled="sorting" @click="this.$emit('remove', {id:element.id, title: element.title})"
          class="btn btn-danger ms-1" :aria-label="$t('common.delete')" :title="$t('common.delete')">
    <i class="bi bi-trash"></i>
  </button>
</template>

<script>
export default {
  name: "EditRemoveButtons",
  props: ['sorting', 'element'],
  emits: ['edit', 'remove']
}
</script>

<style scoped>

</style>