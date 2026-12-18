using Core.Enums;
using Entity.Enums;
using System.Collections.Generic;

namespace DataAccess.DTO.Content.Admin
{
    /// <summary>Düzenleme ekranının okuduğu tek içerik: sayfa ise ekleriyle, blok sayfası ise bloklarıyla.</summary>
    public class DTOAdminContentDetail
    {
        public int Id { get; set; }
        public string Lang { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public string ImageUrl { get; set; }
        public EnumsPageType PageType { get; set; }
        public EnumsCategory? Category { get; set; }
        public bool IsPublished { get; set; }
        public bool AtTop { get; set; }
        public int Order { get; set; }
        public string Link { get; set; }
        public string ExternalLink { get; set; }
        public List<DTOGetContentMedia> Medias { get; set; }
        public List<DTOAdminContentBlock> BlockList { get; set; }
    }

    public class DTOAdminContentBlock
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Subtitle { get; set; }
        public int Order { get; set; }
    }
}
