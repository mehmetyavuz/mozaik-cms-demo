<template>
  <div class="row mb-3">

    <div class="col-9 mb-3">
      <label class="form-label">{{ $t('common.link') }}</label>
      <input type="url" class="form-control" aria-describedby="link-help"
             v-model="item.externalLink" placeholder="https://...">
      <div id="link-help" class="form-text">
        {{ $t('content.linkHelp') }}
      </div>
    </div>

    <div class="col-3 mb-3">
      <label class="form-label">{{ $t('content.category') }}</label>
      <select v-model="item.category" class="form-select">
        <option v-for="(c, index) in commonStore.categories" :key="'category-'+index"
                :selected="item.category === c" :value="index">
          {{ c }}
        </option>
      </select>
    </div>

    <div v-if="!item.externalLink || item.externalLink.length < 1" class="col-9">
      <label class="form-label">{{ $t('common.body') }}</label>
      <!-- Arayüz dili değişince editör yeni dille baştan kurulur (anahtar sarmalayıcıdadır: editör kendi öğesini değiştirir) -->
      <div :key="$i18n.locale">
        <ckeditor v-model="item.body" :editor="editor" :config="{...editorConfig, language: $i18n.locale}"></ckeditor>
      </div>
    </div>

    <div class="col-3">
      <label class="form-label">{{ $t('content.listImage') }}</label>
      <input type="file" class="form-control" ref="image" @change="uploadImage">
      <img v-if="imgSrc == null && item.imageUrl != null" :src="commonStore.sourcePath + item.imageUrl" class="mt-3"
           style="max-height: 200px; max-width: 150px;">
      <img v-if="imgSrc" :src="imgSrc" class="mt-3" style="max-height: 200px; max-width: 150px;">
    </div>
  </div>

  <div v-if="!item.externalLink || item.externalLink.length < 1" class="row">
    <div class="col-6">
      <ContentFileCard :header-input="$t('content.imageTitle')"
                       :header-file-upload="$t('content.images')"
                       :item-key="'image'" ref="fileCardImages">
      </ContentFileCard>
    </div>
    <div class="col-6">
      <ContentFileCard :header-input="$t('content.fileTitle')"
                       :header-file-upload="$t('content.files')"
                       :item-key="'file'" ref="fileCardFiles">
      </ContentFileCard>
    </div>
  </div>

  <div class="row mt-5">
    <div class="col-3">
      <div class="form-check">
        <input v-model="item.atTop" type="checkbox" id="checkbox-top" class="form-check-input"/>
        <label for="checkbox-top" class="form-check-label">
          {{ $t('content.atTop') }}
        </label>
      </div>
    </div>
  </div>
</template>

<script>
import CKEditor from "@ckeditor/ckeditor5-vue"
import "@/assets/js/ckeditor/ckeditor.js"
// Editörün yapısında yalnızca Türkçe gömülüdür; İngilizce arayüz için çevirisi ayrıca yüklenir
import "@/assets/js/ckeditor/translations/en.js"
import ContentFileCard from "./ContentFileCard.vue"
import {useCommonStore} from "@/stores/common"
import {useUserStore} from "@/stores/userStore"
import {API_BASE_URL} from "@/helpers/http"

export default {
  name: 'PageView',
  components: {
    ContentFileCard,
    ckeditor: CKEditor.component
  },
  emits: [],
  props: ['item'],
  setup() {
    const commonStore = useCommonStore()

    return {commonStore}
  },
  data() {
    return {
      editor: ClassicEditor,
      editorConfig: {
        simpleUpload: {
          // Editöre eklenen görsellerin yüklendiği adres
          uploadUrl: API_BASE_URL + '/editor-image-create',

          // Yükleme isteğiyle gönderilen başlıklar
          headers: {
            'x-content-id': this.item.id ? this.item.id : -1,
            Authorization: `Bearer ${useUserStore().user.token}`
          }
        }
      },
      imgSrc: null,
      loading: true
    }
  },
  methods: {
    uploadImage() {
      if (this.$refs.image.files.length > 0) {
        this.item.image = this.$refs.image.files[0]
        this.imgSrc = URL.createObjectURL(this.item.image)
      } else {
        this.item.image = null
        this.imgSrc = null
      }
    },
  }
}
</script>

<style scoped>

</style>