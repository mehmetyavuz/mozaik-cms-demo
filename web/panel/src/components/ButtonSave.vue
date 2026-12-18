<template>
  <div class="row mb-5">
    <div class="col">
      <button ref="button" @click="click" :disabled="loading" class="btn btn-lg btn-primary">
        <div v-if="loading" class="spinner-border spinner-border-sm" role="status">
          <span class="visually-hidden">{{ $t('common.saving') }}</span>
        </div>
        <span v-else>
          <i class="bi bi-check2 me-1"></i> {{ $t('common.save') }}
        </span>
      </button>
    </div>
  </div>
</template>

<script>
import {settle} from '@/helpers/motion'

export default {
  name: "ButtonSave",
  props: ['loading'],
  emits: ['save'],
  methods: {
    click() {
      settle(this.$refs.button, .93)
      this.$emit('save')
    }
  }
}
</script>
