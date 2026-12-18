using System.Collections.Generic;

namespace DataAccess.DTO.Content.Admin
{
    /// <summary>İçerik listesinin bir sayfası ve toplam kayıt sayısı.</summary>
    public class DTOAdminContentPage
    {
        public List<DTOAdminContent> DtoAdminContentList { get; set; }
        public int TotalCount { get; set; }
    }
}
