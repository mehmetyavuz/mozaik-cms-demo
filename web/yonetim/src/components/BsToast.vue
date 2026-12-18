<template>
  <div class="toast-container top-0 end-0 p-4 position-fixed">
    <div :id="this.toastId" ref="toast" class="toast fade" role="alert" aria-live="assertive" aria-atomic="true">
      <div class="toast-header">
        <span class="mz-mark"></span>
        <strong class="me-auto">{{ $t('common.result') }}</strong>
        <button type="button" class="btn-close" data-bs-dismiss="toast" :aria-label="$t('common.close')"></button>
      </div>
      <div class="toast-body">
        <span v-html="content"></span>
      </div>
    </div>
  </div>
</template>

<script>
import {toastIn} from '@/helpers/motion'

export default {
  props: ['toastId','message'],
  watch: {
    message(newValue, oldValue) {
      this.content = newValue
    }
  },
  data() {
    return {
      content: ''
    }
  },
  mounted() {
    // Bildirim her gösterildiğinde giriş hareketi oynatılır
    this.$refs.toast.addEventListener('show.bs.toast', () => toastIn(this.$refs.toast))
  }
}
</script>
