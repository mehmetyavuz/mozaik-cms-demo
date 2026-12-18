<template>
  <div class="ck-content d-grid">
    <div v-html="content.body"></div>
  </div>

  <div v-if="images.length > 0" class="extras">
    <h2>{{ t('resimler') }}</h2>
    <div class="row row-cols-2 row-cols-md-3 row-cols-lg-4 row-cols-xl-5 g-2 g-lg-3">
      <div v-for="item in images" :key="item"
           class="col fancybox">
        <img :src="item.src" @click="startFancy"
             :alt="item.caption"
             :data-caption="item.caption"
             class="thumb"/>
      </div>
    </div>
  </div>

  <div v-if="files.length > 0" class="extras">
    <h2>{{ t('dosyalar') }}</h2>
    <div class="list-group">
      <a v-for="item in files" :href="item.path"
         class="list-group-item d-flex justify-content-between align-items-center">
        {{ item.desc }}
        <span :class="'bi bi-file-earmark-'+ item.icon" class="fs-5"></span>
      </a>
    </div>
  </div>

</template>

<script>
import {useCommonStore} from "@/stores/common"
import {Fancybox} from "@fancyapps/ui"
import {useI18n} from "vue-i18n";

export default {
  name: "ContentPage",
  components: {},
  props: ['content'],
  setup(props) {
    const commonStore = useCommonStore()

    const images = props.content.medias
        .filter(c => c.mediaType === 1)
        .map(m => {
          return {
            src: commonStore.sourcePath + m.path,
            caption: m.description
          }
        })

    const startFancy = () => Fancybox.show(images, {})

    const getFileIcon = (path) => {
      const type = path.substring(path.lastIndexOf('.') + 1)
      switch (type) {
        case 'xls':
        case 'xlsx':
          return 'excel'
        case 'doc':
        case 'docx':
          return 'word'
        default:
          return type
      }
    }
    const files = props.content.medias
        .filter(c => c.mediaType === 2)
        .map(m => {
          return {
            path: commonStore.sourcePath + m.path,
            desc: m.description,
            icon: getFileIcon(m.path)
          }
        })

    const {t} = useI18n()

    return {
      images, files, startFancy, t
    }
  },
}
</script>

<style lang="scss">

@import "../../../node_modules/@fancyapps/ui/dist/fancybox.css";

.fancybox img {
  cursor: zoom-in;
}

.extras {
  margin-top: 3.5rem;
  padding-top: 2rem;
  border-top: 1.5px solid var(--ink);
}

.extras h2 {
  font-size: 1.8rem;
  margin-bottom: 1.25rem;
}

.thumb {
  width: 100%;
  aspect-ratio: 4 / 3;
  object-fit: cover;
  border-radius: 14px;
  border: 1.5px solid var(--ink);
  transition: transform .35s cubic-bezier(.2, .8, .2, 1), box-shadow .35s;
}

.thumb:hover {
  transform: translate(-3px, -3px) rotate(-1deg);
  box-shadow: 6px 6px 0 var(--accent);
}

/*
CKEditor'de düzenlenen içeriğin CKEditor'deki gibi görünmesi için
gerekli css sınıflarının yüklenmesi
*/
@import "@/assets/image.scss";
@import "@/assets/imageinsert.scss";
@import "@/assets/imageresize.scss";
@import "@/assets/imagecaption.scss";
@import "@/assets/imagestyle.scss";

/* aşağıdaki kural, ckeditorde boyutu ayarlanmadan yüklenen resimlerin
    syfanın max-width'ini aşmasını engeller.
 */
img {
  max-width: 100%;
}
</style>