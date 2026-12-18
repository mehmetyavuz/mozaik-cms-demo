<template>
  <!-- Blok sayfa: kişi kartları (ekip, yönetim kurulu vb.) -->
  <div class="people" v-reveal.children>
    <article v-for="(block, index) in content.blocks" :key="'block-' + index" class="card-x person">
      <img :src="block.photoUrl" :alt="block.fullName">
      <div class="info">
        <h3>{{ block.fullName }}</h3>
        <p>{{ block.subTitle }}</p>
        <a v-if="block.link" :href="block.link" target="_blank" rel="noopener">{{ block.link }}</a>
      </div>
    </article>
  </div>
</template>

<script>
export default {
  name: "ContentBlock",
  props: ['content']
}
</script>

<style scoped>
.people { display: grid; grid-template-columns: repeat(auto-fill, minmax(15rem, 1fr)); gap: 1.5rem; }
.person { transition: transform .4s cubic-bezier(.2, .8, .2, 1), box-shadow .4s; }
.person:hover { transform: translate(-4px, -4px) rotate(-1deg); box-shadow: 8px 8px 0 var(--accent); }
img { display: block; width: 100%; aspect-ratio: 1; object-fit: cover; border-bottom: 1.5px solid var(--ink); }
.info { padding: 1.1rem 1.25rem 1.25rem; }
h3 { font-size: 1.3rem; margin: 0 0 .25rem; }
p { margin: 0; color: var(--muted); font-size: .85rem; letter-spacing: .08em; text-transform: uppercase; }
</style>
