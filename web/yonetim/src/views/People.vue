<template>

    <BsToast toastId="toastPeople" :message="toastMessage"></BsToast>

    <div>
        <h1 class="mz-page-title mb-1">{{ $t('people.heading') }}</h1>
        <p class="text-muted mb-4">{{ $t('people.lead') }}</p>
        <div v-if="loading" class="d-flex justify-content-center my-5">
            <div class="spinner-border" role="status">
                <span class="visually-hidden">{{ $t('common.loading') }}</span>
            </div>
        </div>
        <table v-else class="table">
            <thead>
                <tr>
                    <th>{{ $t('people.username') }}</th>
                    <th>{{ $t('people.email') }}</th>
                    <th>{{ $t('people.managedSites') }}</th>
                    <th class="text-center">{{ $t('people.role') }}</th>
                    <th class="text-center">{{ $t('common.status') }}</th>
                </tr>
            </thead>
            <tbody>
                <tr v-for="(item, index) in people" :key="index" class="align-middle table-success"
                    :class="{ 'table-danger': !item.status }">
                    <td><strong>{{ item.userName }}</strong></td>
                    <td>{{ item.email }}</td>
                    <td>
                        <span v-for="(site, idx) in item.siteList" :key="'user-' + idx" class="mz-chip">
                            {{ site }}
                        </span>
                    </td>
                    <td class="text-center">{{ getRole(item.role) }}</td>
                    <td class="text-center">
                        <div class="form-check form-switch d-inline-block">
                            <input class="form-check-input" type="checkbox" role="switch"
                                :aria-label="$t('people.activeLabel', {name: item.userName})"
                                v-model="item.status" @change="updateUser(item)">
                        </div>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
</template>

<script>
import { Toast } from 'bootstrap'
import { HTTP, errorMessage } from '@/helpers/http'
import BsToast from '@/components/BsToast.vue'


export default {
    components: { BsToast },
    data() {
        return {
            loading: false,
            people: [],
            tst: {},
            toastMessage: ''
        };
    },
    methods: {
        getRole(role) {
            return role == 0 ? this.$t('people.roleAdmin') : this.$t('people.roleEditor')
        },
        updateUser(user) {
            const data = {
                id: user.id,
                status: user.status,
                role: user.role
            };
            HTTP.put("userupdate", data)
                .then(res => {
                    this.sites = res.data
                    this.toastMessage = `<div class="alert alert-success" role="alert">${this.$t('people.updated', {
                        name: `<b>${user.userName}</b>`,
                        status: `<b>${this.$t(user.status ? 'people.statusActive' : 'people.statusPassive')}</b>`
                    })}</div>`
                })
                .catch(err => {
                    user.status = !user.status
                    console.log(err)
                    this.toastMessage = `<div class="alert alert-danger" role="alert">
                                        ${errorMessage(err)}
                                        </div>`
                })
                .then(() => {
                    this.tst.show()
                });
        },
        getUsers() {
            this.loading = true;
            HTTP.get("usergetall")
                .then(res => {
                    this.people = res.data;
                })
                .catch(err => {
                    console.log(err);
                })
                .then(() => {
                    this.loading = false;
                });
        }
    },
    mounted() {
        const toast = document.getElementById("toastPeople")
        this.tst = Toast.getOrCreateInstance(toast)

        this.getUsers();
    }
}

</script>