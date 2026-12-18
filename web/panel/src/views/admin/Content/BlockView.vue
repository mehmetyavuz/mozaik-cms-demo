<template>
  <div v-if="loading" class="m-5">
    <div class="h-100">
      <div class="d-flex justify-content-center">
        <div class="spinner-border my-auto" role="status"></div>
      </div>
    </div>
  </div>

  <draggable v-if="blocks.length > 0"
             :list="blocks"
             tag="div" item-key="username"
             ghost-class="ghost"
             class="row row-cols-1 row-cols-md-3 g-4 mt-1"
             @end="sortEnd">
    <template #item="{ element, index }">

      <div class="col mb-5 block">
        <div class="text-center">
          <img :src="getPhoto(element.username)" :alt="element.username"
               class="rounded">
          <div class="p-2">

            <h5 class="title fw-bold">{{ getFullName(element.username) }}</h5>

            <p class="subtitle fs-6" :placeholder="$t('content.subtitle')">
              {{ element.subtitle }}
            </p>

            <em class="link">{{ element.username }}</em>

            <br>

            <a @click="this.$emit('remove-block', index)"
               class="btn btn-danger mt-3">
              <em class="bi bi-trash"></em>
            </a>

          </div>
        </div>
      </div>
    </template>
  </draggable>

  <div class="row my-4">
    <div class="col-4">
      <div class="card text-center h-100">
        <img :src="getPhoto(newBlock.username)" :alt="newBlock.username"
             class="">
        <div class="card-body">

          <!--          <h5 class="card-title">{{ getFullName(newBlock.username) }}</h5>-->
          <input v-model="newBlock.username" list="personalList" class="form-control" :placeholder="$t('content.searchPerson')"
                 @change="personalChanged(newBlock)">
          <datalist id="personalList">
            <option v-for="(personal, index_p) in personalFullList"
                    :key="'personal-' + index_p" :value="personal.userName">
              {{ personal.fullName }}
            </option>
          </datalist>

          <input v-model="newBlock.subtitle" type="text"
                 class="form-control my-3" :placeholder="$t('content.subtitle')">

          <a @click="addBlock(newBlock)"
             class="btn btn-outline-primary btn-lg my-auto">
            <em class="bi bi-plus-lg"></em> {{ $t('common.add') }}
          </a>
        </div>
      </div>
    </div>
  </div>

</template>

<script>
import {HTTP} from "@/helpers/http";
import {useUserStore} from "@/stores/userStore";

import draggable from "vuedraggable";

export default {
  name: 'BlockView',
  components: {draggable},
  emits: ['add-new-block', 'remove-block'],
  props: ['blocks'],
  data() {
    return {
      personalFullList: [],
      loading: true,
      newBlock: {
        username: '',
        subtitle: ''
      }
    }
  },
  mounted() {
    this.getFullPersonalList()
  },
  methods: {
    getFullPersonalList() {
      HTTP.get('/personal-admin-get-list', {params: {domain: useUserStore().user.domain}})
          .then(response => {
            this.personalFullList = response.data
          })
          .catch(err => {
            console.log('personal-admin-get-list:', err)
          })
          .then(() => {
            this.loading = false
          })
    },
    addBlock(block) {
      this.$emit('add-new-block', block)
      this.newBlock = {
        username: '',
        subtitle: ''
      }
    },
    personalChanged(block) {
      block.photo = this.getPhoto(block.username)
    },
    getFullName(username) {
      const personal = this.personalFullList.find(p => p.userName === username)
      if (personal)
        return personal.fullName
    },
    getPhoto(username) {
      const personal = this.personalFullList.find(p => p.userName === username)
      if (personal)
        return personal.photoUrl
    },
    sortEnd() {
      this.blocks.map(item => {
        item.order = this.blocks.indexOf(item)
        return item
      })
    }
  }
}
</script>

<style scoped>
.block:hover {
  cursor: move;
}


img {
  height: 200px;
  object-fit: contain;
}

.title {
  letter-spacing: -.02em;
}

.subtitle {
  color: var(--muted);
  letter-spacing: .04em;
}

.link {
  color: var(--muted);
  font-style: normal;
  font-size: .85rem;
}

.block > div {
  background: var(--paper);
  border: 1.5px solid var(--line-2);
  border-radius: var(--radius);
  padding: 18px 12px 8px;
  height: 100%;
}
</style>