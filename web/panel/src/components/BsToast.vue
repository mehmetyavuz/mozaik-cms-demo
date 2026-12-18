<template>
  <div class="toast-container top-0 end-0 p-4 position-fixed">
    <div id="toastPublic" ref="toast" class="toast fade" role="alert" aria-live="assertive" aria-atomic="true">
      <div class="toast-header">
        <span class="mz-mark"></span>
        <strong class="me-auto">{{ $t('common.result') }}</strong>
        <button type="button" class="btn-close" data-bs-dismiss="toast" :aria-label="$t('common.close')"></button>
      </div>
      <div class="toast-body">
        <span v-html="content"></span>
        <div v-if="detail" class="small text-danger">{{ detail }}</div>
      </div>
    </div>
  </div>
</template>

<script>
import { useToastStore } from '@/stores/toast'
import {toastIn} from '@/helpers/motion'

export default {
  mounted() {
    // Bildirim her gösterildiğinde giriş hareketi oynatılır
    this.$refs.toast.addEventListener('show.bs.toast', () => toastIn(this.$refs.toast))
  },
  computed:{
    content() {
      const toastStore = useToastStore()
      return toastStore.message
    },
    detail() {
      const toastStore = useToastStore()
      return toastStore.detail
    }
  }
}
</script>
