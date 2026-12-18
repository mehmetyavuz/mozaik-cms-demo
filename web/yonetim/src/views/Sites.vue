<template>
  <ModalSite :selectedSite="selectedSite" :templates="templates" @get-sites="getSites"></ModalSite>

  <div>
    <div class="d-flex align-items-end justify-content-between flex-wrap gap-3 mb-4">
      <div>
        <h1 class="mz-page-title mb-1">{{ $t('sites.heading') }}</h1>
        <p class="text-muted m-0">{{ $t('sites.lead') }}</p>
      </div>
      <button class="btn btn-primary" @click="createSite()">
        <i class="bi bi-plus-lg me-1"></i> {{ $t('sites.create') }}
      </button>
    </div>

    <div v-if="loading" class="d-flex justify-content-center my-5">
      <div class="spinner-border" role="status">
        <span class="visually-hidden">{{ $t('common.loading') }}</span>
      </div>
    </div>
    <table v-else class="table">
      <thead>
      <tr>
        <th>{{ $t('sites.site') }}</th>
        <th>{{ $t('sites.domain') }}</th>
        <th>{{ $t('sites.users') }}</th>
        <th>{{ $t('template.label') }}</th>
        <th class="text-center">{{ $t('common.status') }}</th>
        <th class="text-center">{{ $t('common.edit') }}</th>
      </tr>
      </thead>
      <tbody>
      <tr v-for="item in sites" :key="item.id" class="align-middle table-success"
          :class="{ 'table-danger': !item.status }" :style="{'--accent': color(item)}">
        <td>
          <span class="d-inline-flex align-items-center gap-2">
            <span class="mz-swatch" :style="{background: color(item)}" :title="color(item)"></span>
            <strong>{{ item.title }}</strong>
          </span>
        </td>
        <td>
          <a :href="siteUrl(item)" target="_blank" rel="noopener" :title="$t('sites.openSite')">{{ item.domain }}</a>
        </td>
        <td>
          <span v-for="(user, idx) in item.users" :key="'user-' + idx" class="mz-chip"
                :class="{ 'is-off': !user.status }">
            {{ user.username }}
          </span>
        </td>
        <td>{{ templateName(item.templateId) }}</td>
        <td class="text-center">
          {{ getStatus(item.status) }}
        </td>
        <td class="text-center">
          <button class="btn btn-warning" @click="editSite(item)" :aria-label="$t('sites.editSite', {title: item.title})">
            <i class="bi bi-pencil"></i>
          </button>
        </td>
      </tr>
      <tr v-if="sites.length === 0">
        <td colspan="6" class="text-center py-5 mz-empty">{{ $t('sites.empty') }}</td>
      </tr>
      </tbody>
    </table>
  </div>
</template>

<script>
import {tenantUrl} from "@/helpers/platform";
import { Modal } from 'bootstrap'
import { HTTP } from '@/helpers/http'
import ModalSite, {DEFAULT_COLOR, normalizeColor} from '@/components/ModalSite.vue'
import {templateLabel} from '@/helpers/template'

export default {
    components: {
        ModalSite
    },
    data() {
        return {
            modal: null,
            sites: [],
            templates: [],
            selectedSite: {},
            loading: false
        }
    },
    methods: {
        createSite() {
            this.selectedSite = {}
            this.modal.show()
        },
        editSite(site) {
            this.selectedSite = { ...site }
            this.modal.show()
        },
        getStatus(status) {
            return status ? this.$t('common.active') : this.$t('common.passive')
        },
        color(site) {
            return normalizeColor(site.themeColor) || DEFAULT_COLOR
        },
        // Bilinen şablonların adı arayüz dilinde gösterilir; diğerlerinde API'den gelen ad
        // (GET templategetall), o da yoksa numaranın kendisi
        templateName(id) {
            return templateLabel(id, this.templates.find(item => item.id === id))
        },
        // Kiracının ziyaretçi sitesi: alt alan adlı kurulumda kendi adresi, tek adreste ?site= parametresi
        siteUrl(site) {
            return tenantUrl(site.domain, `/${this.$i18n.locale}`)
        },
        getSites() {
            this.loading = true
            HTTP.get('sitegetall')
                .then(res => {
                    this.sites = res.data
                })
                .catch(err => {
                    console.log(err)
                })
                .then(() => {
                    this.loading = false
                })
        },
        getTemplates() {
            HTTP.get('templategetall')
                .then(res => {
                    this.templates = res.data
                })
                .catch(err => console.log(err))
        }
    },
    mounted() {
        const modalEl = document.getElementById('modalSiteEdit')
        this.modal = Modal.getOrCreateInstance(modalEl)

        this.getTemplates()
        this.getSites()
    }
}

</script>
