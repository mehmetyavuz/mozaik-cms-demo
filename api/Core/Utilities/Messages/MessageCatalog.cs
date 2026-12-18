using System;
using System.Collections.Generic;

namespace Core.Utilities.Messages
{
    /// <summary>
    /// İş katmanı iletileri Türkçe üretir; istemci İngilizce isterse yanıt yazılırken buradan çevrilir.
    /// Böylece servisler dil bilgisinden bağımsız kalır.
    /// </summary>
    public static class MessageCatalog
    {
        private static readonly Dictionary<string, string> English = new Dictionary<string, string>
        {
            [Messages.SiteCreateMessage] = "Site created.",
            [Messages.InUserSiteNotFound] = "No site–user assignment found.",
            [Messages.UserNotFoundForSite] = "No user is assigned to this site.",
            [Messages.SiteIdNotFound] = "The site to update was not found.",
            [Messages.CurrentSiteMessage] = "A site with this domain already exists.",
            [Messages.UserNotNull] = "No user assigned.",
            [Messages.UserSiteNotFound] = "Assign at least one user.",
            [Messages.SiteUpdateMessage] = "Site updated.",
            [Messages.UpdateErrorMessage] = "Nothing to update was found.",
            [Messages.ForSiteNotFound] = "Site not found.",
            [Messages.DeleteAll] = "Deleted.",
            [Messages.DeleteAllError] = "Could not delete.",
            [Messages.SiteDeleteSuccess] = "Site deleted.",
            [Messages.UserIdNotFound] = "The user to update was not found.",
            [Messages.UserNotFound] = "User not found.",
            [Messages.UserUpdateMessage] = "User updated.",
            [Messages.UserUpdateErrorMessage] = "No user with this id exists.",
            [Messages.ServiceNoRecord] = "There are no services yet.",
            [Messages.ServiceSuccessList] = "Services listed.",
            [Messages.ServiceSuccessAdded] = "Service added.",
            [Messages.ServiceUpdateMessage] = "Service updated.",
            [Messages.CampaignNoRecord] = "There are no campaigns yet.",
            [Messages.CampaignCreateMessage] = "Campaign added.",
            [Messages.CampaignUpdateMessage] = "Campaign updated.",
            [Messages.TemplateSuccessAdded] = "Template added.",
            [Messages.TemplateNoRecord] = "There are no templates yet.",
            [Messages.TemplateUpdateMessage] = "Template updated.",
            [Messages.SliderItemNoRecord] = "There are no slides yet.",
            [Messages.SliderItemSuccessAdded] = "Slide added.",
            [Messages.SliderItemUpdateMessage] = "Slide updated.",
            [Messages.AuthError] = "Wrong user name or password.",
            [Messages.AuthSuccess] = "Signed in.",
            [Messages.ContactSuccessAdded] = "Contact details added.",
            [Messages.ContactUpdateMessage] = "Contact details updated.",
            [Messages.CurrentContactMessage] = "This site already has contact details in this language.",
            [Messages.MediaSuccessAdded] = "Attachment added.",
            [Messages.MediaSuccessUpdated] = "Attachment updated.",
            [Messages.ContentSuccessAdded] = "Content created.",
            [Messages.ContentSuccessUpdated] = "Content updated.",
            [Messages.MenuItemSuccessAdded] = "Menu item created.",
            [Messages.MenuItemFailedCreate] = "Could not create the menu item.",
            [Messages.MenuItemNotFound] = "Menu item not found.",
            [Messages.ForMenuNotFound] = "Site not found.",
            [Messages.MenuItemUpdateMessage] = "Menu updated.",
            [Messages.StaffBlockFailedCreate] = "Could not create the block.",
            [Messages.StaffBlockSuccessAdded] = "Block created.",
            [Messages.StaffBlockNotFound] = "Block item not found.",
            [Messages.ForStaffBlockNotFound] = "Block not found.",
            [Messages.StaffBlockUpdateMessage] = "Block updated.",
            [Messages.BlockDomainNull] = "The domain is missing or the content is empty.",
            [Messages.ImageErrors] = "The image size or file name is not valid.",
            [Messages.DomainNotFound] = "The domain is required.",
            [Messages.PublicationNoRecord] = "There are no publications yet.",
            [Messages.PublicationSuccessList] = "Publications listed.",
            [Messages.PublicationSuccessAdded] = "Publication added.",
            [Messages.PublicationUpdateMessage] = "Publication updated.",
            [Messages.NumberSuccessAdded] = "Figure created.",
            [Messages.NumberFailedCreate] = "Could not create the figure.",
            [Messages.NumberNotFound] = "Figure not found.",
            [Messages.NumberUpdateMessage] = "Figure updated.",
            [Messages.NumberItemSuccessAdded] = "Figure items created.",
            [Messages.NumberItemFailedCreate] = "Could not create the figure items.",
            [Messages.NumberItemNotFound] = "Figure item not found.",
            [Messages.NumberItemUpdateMessage] = "Figure items updated.",
            [Messages.SiteTitleDomainRequired] = "Site name and domain are required.",
            [Messages.TemplateNotFound] = "The selected template was not found.",
            [Messages.ContentTitleRequired] = "A title is required.",
            [Messages.MediaTypeNotAllowed] = "Attachments must be .jpg, .jpeg, .png, .gif, .pdf, .doc, .docx, .xls, .xlsx or .zip.",
            [Messages.ImageRequired] = "Choose an image.",
            [Messages.NumberDeleted] = "Figure deleted.",
            [Messages.ContentNotFound] = "Content not found.",
            [Messages.ImageCheckError] = "The uploaded file is not valid.",
            [Messages.SuccessAdded] = "Added.",
            [Messages.ImageNotFound] = "No image to upload was found.",
            [Messages.ErrorAdded] = "This record already exists.",
            [Messages.BlockContentError] = "The submitted records were not found.",
            [Messages.SuccessList] = "Order updated.",
            [Messages.ErrorUploadImage] = "The file is too large.",
            [Messages.ErrorGet] = "No data found.",
            [Messages.FileTooLarge] = "The file cannot be larger than 5 MB.",
            [Messages.ImageTypeNotAllowed] = "Images must be .jpg, .jpeg, .png or .gif.",
            [Messages.LoginRequired] = "Sign in to do this.",
            [Messages.DemoSessionExpired] = "Your demo session has ended. Sign in again to make changes.",
            [Messages.DemoStorageFull] = "Your demo workspace is full. Sign out and in again to reset it.",
            [Messages.SiteDomainInvalid] = "The domain may contain only lowercase letters, digits and hyphens, and cannot start or end with a hyphen.",
        };

        /// <summary>Accept-Language başlığından desteklenen dili seçer; bilinmeyen diller Türkçeye düşer.</summary>
        public static string PickLanguage(string acceptLanguage)
        {
            return !string.IsNullOrWhiteSpace(acceptLanguage)
                   && acceptLanguage.TrimStart().StartsWith("en", StringComparison.OrdinalIgnoreCase) ? "en" : "tr";
        }

        public static string Translate(string message, string lang)
        {
            if (lang == "en" && message != null && English.TryGetValue(message, out var translated))
            {
                return translated;
            }
            return message;
        }
    }
}
