using System;
using System.Collections.Generic;

namespace DataAccess.DTO.Content
{
    public class DTOSiteTemplate
    {
        public int SiteId { get; set; }
        public int TemplateId { get; set; }
        public string Name { get; set; }
        public string ThemeColor { get; set; }
    }

    public class DTOContentListItem
    {
        public string Title { get; set; }
        public string Link { get; set; }
        public DateTime PublishDate { get; set; }
    }

    public class DTOContentPagedList
    {
        public List<DTOContentListItem> ContentList { get; set; }
        public int Total { get; set; }
    }

    public class DTOSearchItem
    {
        public string Title { get; set; }
        public string Body { get; set; }
        public string Link { get; set; }
    }

    public class DTOSearchResult
    {
        public List<DTOSearchItem> SearchItems { get; set; }
        public int Total { get; set; }
    }

    public class DTONewsItem
    {
        public string Title { get; set; }
        // Aynı görsel iki adla döner: ana sayfa ızgarası "image", haber sitesi "imageUrl" okur.
        public string Image { get; set; }
        public string ImageUrl { get; set; }
        public string Link { get; set; }
        public DateTime PublishDate { get; set; }
    }

    public class DTONewsCategoryRow
    {
        public string Category { get; set; }
        public int CategoryId { get; set; }
        public List<DTONewsItem> News { get; set; }
    }
}
