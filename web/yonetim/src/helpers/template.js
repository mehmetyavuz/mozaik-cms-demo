import {t, te} from '@/lang/i18n'

// Şablonun arayüz dilindeki adı. Adlar API'den veri olarak (Türkçe) gelir; bilinen şablonlar
// numarasına göre çevrilir, bilinmeyenlerde API'nin adı, o da yoksa numara gösterilir.
export const templateLabel = (id, template) => {
    const key = `template.${id}`
    if (te(key)) {
        return t(key)
    }
    return template && template.name ? template.name : t('template.unknown', {id})
}
