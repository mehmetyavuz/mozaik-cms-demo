using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.Messages
{
    public static class Messages
    {
        // Yeni kullanıcıya atanan e-posta adresinin uzantısı.
        public const string DefaultEmailDomain = "@mozaik.example";

        public static string SiteCreateMessage = "Site başarı ile eklendi.";
        public static string InUserSiteNotFound ="Site-Kullanıcı eşleşmesi bulunamadı.";
        
        public static string UserNotFoundForSite = "Bu site için kullanıcı tanımalaması bulunamadı..";
        public static string SiteIdNotFound = "Güncellenecek site bulunamamıştır.";
        public static string CurrentSiteMessage = "Bu alan adına sahip bir site mevcut!";
        public static string UserNotNull = "Kullanıcı atanmamış.";
        public static string UserSiteNotFound = "Kullanıcı atama işlemi yapılmalıdır";
        public static string SiteUpdateMessage = "Site başarı ile güncellendi.";
        public static string UpdateErrorMessage = "Güncellenecek veri bulunamadı";
        public static string ForSiteNotFound = "Böyle bir site bulunamadı";

        public static string DeleteAll = "Başarı ile silindi";
        public static string DeleteAllError = "Silme işleminde hata var";

        public static string SiteDeleteSuccess = "Site başarı ile silinmiştir.";

        public static string UserIdNotFound = "Güncellenecek kullanıcı bulunamamıştır.";
        public static string UserNotFound = "Kullanıcı bulunamadı.";
        public static string UserUpdateMessage = "Kullancıı başarı ile güncellendi.";
        public static string UserUpdateErrorMessage = "Veritabanında bu Id sahip bir kullanıcı bulunamadı.";

        public static string ServiceNoRecord = "Veritabanında servis kaydı bulunmamaktadır.";
        public static string ServiceSuccessList = "Servis başarı ile listelendi.";
        public static string ServiceSuccessAdded = "Servis başarı ile eklendi.";
        public static string ServiceUpdateMessage = "Servis başarı ile güncellendi.";
        
        public static string CampaignNoRecord = "Veritabanında kampanya kaydı bulunmamaktadır.";
        public static string CampaignCreateMessage = "Kampanya başarı ile eklendi.";
        public static string CampaignUpdateMessage = "Kampanya başarı ile güncellendi.";

        public static string TemplateSuccessAdded = "Template başarı ile eklendi.";
        public static string TemplateNoRecord = "Veritabanında template kaydı bulunmamaktadır.";
        public static string TemplateUpdateMessage = "Template başarı ile güncellendi.";
        
        public static string SliderItemNoRecord = "Veritabanında slider kaydı bulunmamaktadır.";
        public static string SliderItemSuccessAdded = "Slider başarı ile eklendi.";
        public static string SliderItemUpdateMessage = "Slider başarı ile güncellendi.";

        public static string AuthError = "Kullanıcı adı yada şifre hatalı";
        public static string AuthSuccess = "Kullanıcı girişi başarılı";

        public static string ContactSuccessAdded = "İletişim başarı ile eklendi.";
        public static string ContactUpdateMessage = "İletişim başarı ile güncellendi.";
        public static string CurrentContactMessage = "Bu site için bu dilde zaten içerik mevcut!";

        public static string MediaSuccessAdded = "Medya başarı ile eklendi.";
        public static string MediaSuccessUpdated = "Medya başarı ile güncellendi.";

        public static string ContentSuccessAdded = "İçerik başarı ile oluşturuldu.";
        public static string ContentSuccessUpdated = "İçerik başarı ile güncelleştirildi.";

        public static string MenuItemSuccessAdded = "Menü başarı ile oluşturuldu.";
        public static string MenuItemFailedCreate = "Menü oluşturulamadı.";
        public static string MenuItemNotFound = "Menü elemanı bulunamadı.";
        public static string ForMenuNotFound = "Böyle bir site bulunamadı";
        public static string MenuItemUpdateMessage = "Menü başarı ile güncellendi.";

        public static string StaffBlockFailedCreate = "Blok oluşturulamadı.";
        public static string StaffBlockSuccessAdded = "Blok başarı ile oluşturuldu.";
        public static string StaffBlockNotFound = "Blok elemanı bulunamadı.";
        public static string ForStaffBlockNotFound = "Böyle bir blok bulunamadı";
        public static string StaffBlockUpdateMessage = "Blok başarı ile güncellendi.";
        public static string BlockDomainNull = "Domain alanı eklenmemiş yada içerik boş gönderilmiştir";

             public static string ImageErrors = "Görsel boyutunda yada dosya adında hata.";
        public static string DomainNotFound = "Domain alanı boş geçilemez..";


        public static string PublicationNoRecord = "Veritabanında yayin kaydı bulunmamaktadır.";
        public static string PublicationSuccessList = "Yayınlar başarı ile listelendi.";
        public static string PublicationSuccessAdded = "Yayın başarı ile eklendi.";
        public static string PublicationUpdateMessage = "Yayın başarı ile güncellendi.";

        public static string NumberSuccessAdded = "Sayılar başarı ile oluşturuldu.";
        public static string NumberFailedCreate = "Sayılar oluşturulamadı.";
        public static string NumberNotFound = "Sayı alt elemanı bulunamadı.";
        public static string NumberUpdateMessage = "Sayılar başarı ile güncellendi.";

        public static string NumberItemSuccessAdded = "Sayı elemanları başarı ile oluşturuldu.";
        public static string NumberItemFailedCreate = "Sayı elemanları oluşturulamadı.";
        public static string NumberItemNotFound = "Sayı elemanı bulunamadı.";
        public static string NumberItemUpdateMessage = "Sayı Elemanları başarı ile güncellendi.";

        public static string SiteTitleDomainRequired = "Site adı ve alan adı boş olamaz.";
        public static string TemplateNotFound = "Seçilen şablon bulunamadı.";
        public static string ContentTitleRequired = "İçerik başlığı boş olamaz.";
        public static string MediaTypeNotAllowed = "Ekler .jpg, .jpeg, .png, .gif, .pdf, .doc, .docx, .xls, .xlsx, .zip türlerinden biri olmalıdır.";
        public static string ImageRequired = "Bir görsel seçmelisiniz.";
        public static string NumberDeleted = "Sayı başarı ile silindi.";
        public static string ContentNotFound = "İçerik Bulunamadı";
        public static string ImageCheckError = "Yüklenen dosyada hata vardır";
        public static string SuccessAdded = "Başarı ile eklendi";
        public static string ImageNotFound = "Yüklenecek görsel bulunamadı.";
        public static string ErrorAdded = "Daha önce eklenmiş böyle bir kayıt mevcuttur.";
        public static string BlockContentError = "Gönderilen datalar veritabanında bulunmamamıştır.";
        public static string SuccessList = "Sıralama başarı ile güncellendi.";
        
        
        public static string ErrorUploadImage = "Dosya boyutu aşıldı..";
        public static string ErrorGet = "Veri bulunamadı..";
        
        public static string FileTooLarge = "Dosya boyutu 5MB 'dan büyük olamaz!";
        public static string ImageTypeNotAllowed = "Eklediginiz görsel .jpg, .jpeg, .png, .gif türlerinden birisi olmalıdır";
        public static string LoginRequired = "Bu işlem için giriş yapmalısınız.";
        public static string DemoSessionExpired = "Demo oturumunuz sona ermiş. Değişiklik yapmak için yeniden giriş yapın.";
        public static string DemoStorageFull = "Demo çalışma alanının depolama sınırı doldu. Çıkış yapıp yeniden girerek sıfırlayabilirsiniz.";
        public static string SiteDomainInvalid = "Alan adı yalnızca küçük harf, rakam ve tire içerebilir; tireyle başlayıp bitemez.";
    }
}
