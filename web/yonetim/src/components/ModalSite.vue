<template>
    <BsToast toastId="toastSites" :message="toastMessage"></BsToast>

    <div class="modal fade" id="modalSiteEdit" tabindex="-1" aria-labelledby="modalSiteEditLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title d-flex align-items-center gap-2" id="modalSiteEditLabel">
                        <span class="mz-swatch" :style="{background: previewColor}"></span>
                        {{ isNew ? $t('sites.modalCreate') : $t('sites.modalUpdate') }}
                    </h5>
                </div>
                <div class="modal-body">
                    <div class="mb-3">
                        <label for="inputTitle" class="form-label">{{ $t('sites.name') }}</label>
                        <input v-model="site.title" type="text" class="form-control" id="inputTitle">
                    </div>
                    <div class="mb-3">
                        <label for="inputDomain" class="form-label">{{ $t('sites.domainLabel') }}</label>
                        <input v-model="site.domain" type="text" class="form-control" id="inputDomain"
                               :placeholder="$t('sites.domainPlaceholder')">
                    </div>
                    <div class="row g-3 mb-3">
                        <div class="col-7">
                            <label for="inputTemplate" class="form-label">{{ $t('template.label') }}</label>
                            <select v-if="templates && templates.length > 0" v-model.number="site.templateId"
                                    class="form-select" id="inputTemplate">
                                <option v-for="t in templates" :key="t.id" :value="t.id">{{ templateLabel(t.id, t) }}</option>
                            </select>
                            <input v-else v-model="site.templateId" type="text" class="form-control" id="inputTemplate">
                        </div>
                        <div class="col-5">
                            <label for="inputColorText" class="form-label">{{ $t('sites.themeColor') }}</label>
                            <div class="d-flex align-items-center gap-2">
                                <input v-model="site.themeColor" type="color" class="form-control flex-shrink-0"
                                       id="inputColor" :aria-label="$t('sites.colorPicker')">
                                <input v-model.trim="site.themeColor" type="text" class="form-control"
                                       id="inputColorText" maxlength="7" placeholder="#ff5a3c" spellcheck="false">
                            </div>
                        </div>
                    </div>
                    <div class="mb-3">
                        <label for="inputUsers" class="form-label">{{ $t('sites.siteUsers') }}</label>
                        <input v-model="usersString" type="text" class="form-control" id="inputUsers"
                               :placeholder="$t('sites.usersPlaceholder')">
                    </div>
                    <div>
                        <label for="flexSwitchCheckChecked" class="form-label">{{ $t('sites.siteStatus') }}</label>
                        <div class="form-check form-switch">
                            <input class="form-check-input" type="checkbox" role="switch" id="flexSwitchCheckChecked"
                                v-model="site.status">
                            <label class="form-check-label" for="flexSwitchCheckChecked">
                                {{ getStatus(site.status) }}
                            </label>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">{{ $t('common.cancel') }}</button>
                    <button type="button" class="btn btn-primary" @click="saveSite">{{ $t('common.save') }}</button>
                </div>
            </div>
        </div>
    </div>
</template>

<script>
import {HTTP, errorMessage} from '@/helpers/http'
import {Modal, Toast} from 'bootstrap'
import BsToast from '@/components/BsToast.vue'
import {templateLabel} from '@/helpers/template'

// API'nin de varsayılanı: geçersiz ya da boş renk bu değere döner
export const DEFAULT_COLOR = '#ff5a3c'

// "#rrggbb" biçimindeyse rengi (küçük harfle), değilse null döner
export const normalizeColor = (color) =>
    typeof color === 'string' && /^#[0-9a-f]{6}$/i.test(color.trim()) ? color.trim().toLowerCase() : null

export default {
  emits: ['getSites'],
  components: {BsToast},
  props: ['selectedSite', 'templates'],
  watch: {
    selectedSite(newValue, oldValue) {
      this.usersString = ""
      this.isNew = true
      this.site = {
        status: true,
        users: [],
        templateId: this.templates && this.templates.length > 0 ? this.templates[0].id : 1,
        themeColor: DEFAULT_COLOR
      }

      if (newValue.title) {
        this.isNew = false
        this.site = {...newValue, themeColor: normalizeColor(newValue.themeColor) || DEFAULT_COLOR}
        if (newValue.users)
          this.usersString = newValue.users.filter(u => u.status).map(u => u.username).join(', ')
      }
    }
  },
  data() {
    return {
      site: {},
      modal: null,
      loading: false,
      isNew: false,
      usersString: "",
      tst: {},
      toastMessage: ''
    }
  },
  computed: {
    previewColor() {
      return normalizeColor(this.site.themeColor) || DEFAULT_COLOR
    }
  },
  methods: {
    saveSite() {
      const users = this.usersString.replace(/\s+/g, '').split(',')
          .filter(name => name.length > 0)
          .map(name => ({username: name}))
      const data = {
        title: this.site.title,
        domain: this.site.domain,
        templateId: parseInt(this.site.templateId),
        themeColor: this.previewColor,
        status: this.site.status,
        users: users
      }

      const request = this.isNew
          ? HTTP.post('sitecreate', data)
          : HTTP.put('siteupdate', {...data, id: this.site.id})
      const done = this.isNew ? 'sites.created' : 'sites.updated'

      request
          .then(res => {
            this.toastMessage = `<div class="alert alert-success" role="alert">
                                   ${this.$t(done, {title: `<b>${this.site.title}</b>`})}
                                 </div>`
            this.$emit('getSites')
          })
          .catch(err => {
            console.log(err)
            this.toastMessage = `<div class="alert alert-danger" role="alert">
                                   ${errorMessage(err)}
                                 </div>`
          })
          .then(() => {
            this.modal.hide()
            this.tst.show()
          })
    },
    templateLabel,
    getStatus(status) {
      return status ? this.$t('common.active') : this.$t('common.passive')
    },
  },
  mounted() {
    const modalEl = document.getElementById('modalSiteEdit')
    this.modal = Modal.getOrCreateInstance(modalEl)

    const toast = document.getElementById("toastSites")
    this.tst = Toast.getOrCreateInstance(toast)
  }
}
</script>
