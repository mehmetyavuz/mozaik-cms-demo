<template>
  <label class="form-label">{{ headerFileUpload }}</label>
  <input type="file" multiple class="form-control"
         :accept="this.itemKey === 'image' ? '.jpeg,.jpg,.png' : '.doc,.docx,.xls,.xlsx,.pdf,.zip'"
         ref="files" @change="uploadFiles">

  <div class="container">

    <draggable v-model="items" tag="div" item-key="id" :sort="true">
      <template #item="{ element }">
        <div class="row my-2">
          <div class="card px-0">
            <div class="row g-0 align-items-center">
              <div class="col-md-1 text-center move-item">
                <i class="bi bi-grip-vertical fs-4"></i>
              </div>
              <div class="col-md-2 text-center">

                <template v-if="this.itemKey === 'image'">
                  <img v-if="element.file" :src="commonStore.sourcePath + element.file"
                       class="card-img-top mw-100" :alt="element.description">
                  <img v-else :src="element.src" class="card-img-top mw-100" :alt="element.description">
                </template>
                <i v-else :class="'bi bi-file-earmark-'+ fileIcon(element) +' fs-1'"></i>

              </div>
              <div class="col-md-9">
                <div class="card-body">
                  <div class="row align-items-center">
                    <div class="col-10">
                      <label class="form-label">
                        {{ headerInput }}
                      </label>
                      <input type="text" class="form-control" v-model="element.description">
                      <div class="form-text">
                        <span v-if="element.name">{{ element.name }}</span>
                        <div v-else>
                          <a :href="commonStore.sourcePath + element.file" target="_blank"
                             class="btn btn-sm">
                            <i class="me-1 bi bi-box-arrow-up-right"></i> {{ $t('common.open') }}
                          </a>
                          <button @click="copyLink(commonStore.sourcePath + element.file)"
                                  class="btn btn-sm ms-4">
                            <i class="me-1 bi bi-clipboard"></i> {{ $t('common.copy') }}
                          </button>
                        </div>
                      </div>
                    </div>
                    <div class="col-2">
                      <a @click="this.deleteFile(element)" class="btn btn-outline-danger"
                         :aria-label="$t('common.delete')" :title="$t('common.delete')">
                        <i class="bi bi-trash"></i>
                      </a>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </template>
    </draggable>
  </div>
</template>

<script>
import draggable from 'vuedraggable'
import {useContentEditStore} from "@/stores/contentEdit";
import {useCommonStore} from "@/stores/common";

export default {
  name: 'ContentFileCard',
  components: {draggable},
  props: {
    itemKey: String,
    headerInput: String,
    headerFileUpload: String
  },
  setup() {
    const contentEditStore = useContentEditStore()
    const commonStore = useCommonStore()
    return {contentEditStore, commonStore}
  },
  computed: {
    items: {
      get() {
        return this.itemKey === 'image'
            ? this.contentEditStore.images
            : this.contentEditStore.files
      },
      set(newValue) {
        if (this.itemKey === 'image') {
          this.contentEditStore.images = newValue
        } else {
          this.contentEditStore.files = newValue
        }
      }
    }
  },
  methods: {
    uploadFiles() {
      if (this.$refs.files.files.length > 0) {
        for (const file of this.$refs.files.files) {

          if (this.itemKey === 'image') {

            this.contentEditStore.images.push({
              image: file,
              name: file.name,
              src: URL.createObjectURL(file)
            })

          } else {

            let type = 0
            if (file.name.indexOf('.xlsx') > 0 || file.name.indexOf('.xls') > 0)
              type = 1
            else if (file.name.indexOf('.doc') > 0 || file.name.indexOf('.docx') > 0)
              type = 2
            else if (file.name.indexOf('.pdf') > 0)
              type = 3
            else if (file.name.indexOf('.zip') > 0)
              type = 4

            this.contentEditStore.files.push({
              file: file,
              name: file.name,
              src: URL.createObjectURL(file),
              mediaType: type
            })

          }
        }
      }
    },
    // Simge dosya uzantısına göre seçilir (kayıtlı eklerde tür yalnızca "dosya" olarak tutulur)
    fileIcon(element) {
      const name = (element.name || (typeof element.file === 'string' ? element.file : '') || '').toLowerCase()
      if (name.endsWith('.xls') || name.endsWith('.xlsx')) return 'excel'
      if (name.endsWith('.doc') || name.endsWith('.docx')) return 'word'
      if (name.endsWith('.pdf')) return 'pdf'
      if (name.endsWith('.zip')) return 'zip'
      return 'text'
    },
    deleteFile(file) {
      if (this.itemKey === 'image') {
        this.contentEditStore.images = this.contentEditStore.images.filter(i => i !== file)
      } else {
        this.contentEditStore.files = this.contentEditStore.files.filter(i => i !== file)
      }
    },
    copyLink(link) {
      navigator.clipboard.writeText(link)
      alert(this.$t('content.linkCopied'))
    }
  }
}
</script>

<style scoped>
.move-item:hover {
  cursor: move;
}
</style>