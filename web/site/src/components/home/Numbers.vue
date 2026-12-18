<template>
  <section v-if="list && list.length" class="numbers">
    <div class="wrap">
      <span class="eyebrow">{{ t('rakamlarla') }}</span>
      <div class="grid" v-reveal.children>
        <button v-for="(item, index) in list" :key="'number-' + index" @click="showDetails(item.body)">
          <span class="count" :ref="el => register(el, item.count)">{{ item.count }}</span>
          <span class="label">{{ item.title }}</span>
          <span class="plus">+</span>
        </button>
      </div>
    </div>
  </section>

  <div id="modal-numbers" class="modal fade" tabindex="-1">
    <div class="modal-dialog modal-dialog-centered">
      <div class="modal-content">
        <div class="modal-body p-5" v-html="details"></div>
      </div>
    </div>
  </div>
</template>

<script setup>
import {ref} from "vue";
import {useI18n} from "vue-i18n";
import {Modal} from 'bootstrap'
import {countUp} from "@/helpers/motion";

defineProps(['list'])
const {t} = useI18n()

const details = ref('')
const counted = new WeakSet()

// Her sayı ekrana girdiğinde bir kez sıfırdan sayar
const register = (el, count) => {
  if (el && !counted.has(el)) {
    counted.add(el)
    countUp(el, count)
  }
}

const showDetails = (body) => {
  if (!body) return
  details.value = body.replace('<table', '<table class="table table-bordered table-striped" ')
  Modal.getOrCreateInstance(document.querySelector('#modal-numbers')).show()
}
</script>

<style scoped>
.numbers { background: var(--ink); color: var(--cream); padding: clamp(3rem, 7vw, 6rem) 0; }
.eyebrow { color: var(--cream); }
.grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(13rem, 1fr)); gap: 1rem; margin-top: 2rem; }
button { position: relative; text-align: left; background: none; color: inherit; border: 1.5px solid rgba(255, 255, 255, .25); border-radius: var(--radius); padding: 1.75rem 1.5rem; display: flex; flex-direction: column; gap: .5rem; transition: background .3s, color .3s, border-color .3s, transform .35s cubic-bezier(.2, .8, .2, 1); }
button:hover { background: var(--accent); color: var(--on-accent); border-color: var(--accent); transform: translateY(-6px) rotate(-1deg); }
.count { font-family: var(--display); font-weight: 800; font-size: clamp(2.8rem, 6vw, 4.6rem); line-height: 1; letter-spacing: -.04em; font-variant-numeric: tabular-nums; }
.label { font-size: .85rem; letter-spacing: .12em; text-transform: uppercase; opacity: .8; }
.plus { position: absolute; top: 1rem; right: 1.2rem; font-size: 1.4rem; transition: transform .35s; }
button:hover .plus { transform: rotate(90deg); }
</style>
