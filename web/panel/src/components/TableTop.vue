<template>
  <nav class="navbar mb-2">
    <div class="container-fluid p-0">
      <div class="d-flex" role="search">
        <div v-if="!sorting" class="d-flex">
          <div class="btn-group me-3" role="group" :aria-label="$t('common.contentLanguage')" :title="$t('common.contentLanguage')">
            <input type="radio" class="btn-check" name="btn-radio-lang" id="btn-radio-lang-tr" autocomplete="off"
                   :checked="selectedLang === 'tr'" @change="this.$emit('switch-lang')">
            <label class="btn btn-outline-success" for="btn-radio-lang-tr">TR</label>

            <input type="radio" class="btn-check" name="btn-radio-lang" id="btn-radio-lang-en" autocomplete="off"
                   :checked="selectedLang === 'en'" @change="this.$emit('switch-lang')">
            <label class="btn btn-outline-success" for="btn-radio-lang-en">EN</label>
          </div>

        </div>
        <div v-else>
          <p class="m-0 text-info">
            <i class="bi bi-arrows-expand"></i>
            {{ $t('table.dragHint') }}
          </p>
        </div>
      </div>
      <div>
        <button v-if="sortable && !sorting && itemsLength > 0" @click="this.$emit('change-order')"
                class="btn btn-outline-primary me-2">
          <i class="bi bi-arrows-expand"></i>
          {{ $t('table.changeOrder') }}
        </button>
        <button v-if="!sorting" @click="this.$emit('create')" class="btn btn-outline-primary">
          <i class="bi bi-plus"></i>
          {{ $t('table.create') }}
        </button>
        <div v-if="sortable && sorting">
          <button @click="this.$emit('save-order')" class="btn btn-outline-success me-2">
            {{ $t('table.saveOrder') }}
          </button>
          <button @click="this.$emit('cancel-order')" class="btn btn-outline-danger">
            {{ $t('common.cancel') }}
          </button>
        </div>
      </div>
    </div>
  </nav>
</template>

<script>
export default {
  name: "TableTop",
  emits: [
    'create',
    'save-order',
    'cancel-order',
    'change-order',
    'switch-lang'
  ],
  props: [
    'sortable',
    'sorting',
    'selectedLang',
    'itemsLength'
  ]
}
</script>

<style scoped>

</style>