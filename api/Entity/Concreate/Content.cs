
using Core.Enums;
using Entity.Base;
using Entity.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Concreate
{
    public class Content: BaseEntity
    {
        
        public int SiteId { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public string ExternalLink { get; set; }
        public EnumsCategory? Category { get; set; }
        public EnumsPageType? PageType { get; set; }
        public DateTime PublishDateTime { get; set; }
        public string ImageUrl{ get; set; }

        public bool IsDeleted { get; set; } = false;
        public bool IsPublished { get; set; } = true;
        public string LangCode { get; set; }
        public string Link { get; set; }
        public int Order { get; set; }
        public bool AtTop { get; set; }  // TODO : Eğer her ikisi de işaretli ise order bak, order da aynı ise alfabetik.

        public virtual User User { get; set; }
        public virtual ICollection<Media> Medias { get; set; } 
        public virtual ICollection<MenuItem> MenuItems { get; set; }
        public virtual ICollection<EditorImage> EditorImages { get; set; }

        public virtual ICollection<Block> Blocks { get;set;}
        
        public virtual Site Site { get; set; }
    }

  
}
