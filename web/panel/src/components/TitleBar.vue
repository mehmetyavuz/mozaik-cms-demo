<template>
  <nav aria-label="breadcrumb">
    <ol class="breadcrumb">
      <li class="breadcrumb-item"><a href="#" @click.prevent="$router.push({name: route})">{{ previousTitle }}</a></li>
      <li class="breadcrumb-item active" aria-current="page">{{ title }}</li>
    </ol>
  </nav>
</template>

<script>
export default {
  name: "TitleBar",
  props: {
    route: String,
    title: String,
    previousTitle: String
  }
}
</script>
