<template>
  <draggable
      v-if="sortable"
      :list="this.items"
      group="menu"
      class="dragArea my-1"
      tag="div"
      item-key="title"
      ghost-class="ghost-class"
  >
    <template #item="{ element }">
      <div>
        <div class="row mx-0 p-2 border-bottom align-items-center sort-row">
          <div class="col-12" :style="'padding-left:' + (level) * 20 + 'px' ">
            <i class="bi bi-arrows-move mx-3"></i> {{ element.title }}
          </div>
        </div>
        <RecursiveTable :sortable="sortable" :items="element.children" @delete-item="this.remove" :level="level+1"/>
      </div>
    </template>
  </draggable>
  <div v-else v-for="element in items" :key="element.id">
    <div class="row mx-0 p-2 px-3 align-items-center mz-row" :class="element.isPublished ? 'published' : 'passive'">
      <div class="col-4" :style="'padding-left:' + (level) * 20 + 'px' ">
        {{ element.title }}
      </div>
      <div class="col-4">
        <a v-if="getLink(element)" :href="getLink(element)" target="_blank" rel="noopener noreferrer">{{ element.link }}</a>
        <span v-else>-</span>
      </div>
      <div class="col-2">
        {{ element.isPublished ? $t('common.published') : $t('common.notPublished') }}
      </div>
      <div class="col-2 text-end">
        <button @click="edit(element)" class="btn btn-warning" :aria-label="$t('common.edit')" :title="$t('common.edit')"><i class="bi bi-pencil"></i></button>
        <button @click="this.$emit('delete-item', {id: element.id, title: element.title})"
                class="btn btn-danger ms-1" :aria-label="$t('common.delete')" :title="$t('common.delete')"><i class="bi bi-trash"></i>
        </button>
      </div>
    </div>
    <RecursiveTable :items="element.children" @delete-item="this.remove" :level="level+1"/>
  </div>
</template>

<script>
import draggable from "vuedraggable";
import {useCommonStore} from "@/stores/common";
import {useUserStore} from "@/stores/userStore";
import {siteLinkUrl} from "@/helpers/site";

export default {
  name: "RecursiveTable",
  emits: ['delete-item'],
  props: ['level', 'items', 'sortable'],
  components: {draggable},
  methods: {
    remove({id, title}) {
      this.$emit('delete-item', {id: id, title: title})
    },
    edit(item) {
      const commonStore = useCommonStore()
      commonStore.selected = item
      this.$router.push({name: 'menu-edit'})
    },
    getLink(element) {
      // Oturum kapatılırken liste bir kez daha çizilir; o anda kullanıcı yoktur
      const user = useUserStore().user
      return user ? siteLinkUrl(user.domain, element.lang, element.link) : null
    }
  },
  computed: {}
}
</script>

<style scoped>
.published, .passive {
  border-bottom: 1px solid var(--line);
  box-shadow: inset 4px 0 0 var(--accent);
}

.published:hover, .passive:hover {
  background-color: rgba(20, 18, 31, .03);
}

/* Yayında olmayan menü öğeleri */
.passive {
  color: var(--muted);
  box-shadow: inset 4px 0 0 var(--line-2);
  background-image: repeating-linear-gradient(-45deg, rgba(20, 18, 31, .045) 0 8px, transparent 8px 16px);
}

.sort-row {
  cursor: move;
  border-color: var(--line) !important;
}
</style>