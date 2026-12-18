<template>
  <div class=" bg-primary text-white">
    <div class="container">
      <div class="row py-4 align-items-center text-center">
        <div v-for="(item, index) in list" :key="'number-' + index"
             @click="showDetails(item.body)"
             class="p-4" :class="index > 3 ? 'col-4' : 'col-3'">
          <div class="p-4">
            <h2 class="">
              {{ item.count }}
            </h2>
            <h6>
              {{ item.title.toLocaleUpperCase() }}
            </h6>
          </div>
        </div>
      </div>
    </div>
  </div>

  <div id="modal-numbers" class="modal" tabindex="-1">
    <div class="modal-dialog modal-dialog-centered">
      <div class="modal-content">
        <div class="modal-body p-5">
          <div v-html="details"></div>
        </div>
      </div>
    </div>
  </div>

</template>

<script>
import {Modal} from 'bootstrap'
import {useCommonStore} from "@/stores/common";

export default {
  props: ['list'],
  setup() {
    const commonStore = useCommonStore()
    const counterBg = "url('/imgs/bg-counter.png')"
    return {counterBg}
  },
  data() {
    return {
      items: [],
      details: '',
      modal: null
    }
  },
  mounted() {
    const myModalEl = document.querySelector('#modal-numbers');
    this.modal = Modal.getOrCreateInstance(myModalEl);
  },
  methods: {
    showDetails(body) {
      this.details = body.replace('<table', '<table class="table table-bordered table-striped" ')
      this.modal.show()
    }
  }
}

</script>

<style scoped>
.row > div {
  background-repeat: no-repeat;
  background-position: center;
  background-image: v-bind(counterBg);
}

.row > div:hover {
  cursor: pointer;
}
</style>