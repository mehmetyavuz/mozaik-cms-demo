using Entity.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Concreate
{
    public class MenuItem: BaseEntity
    {
        public int? ContentId { get; set; }
        public int ParentId { get; set; }
        public int SiteId { get; set; }
        public string Title { get; set; }
        public string URL { get; set; }
        public bool IsDeleted { get; set; } = false;
        public bool IsPublished { get; set; } = true;
        public string LangCode { get; set; }
        public int Order { get; set; } // SIRALAMA
        public bool IsPassive { get; set; }   
        
        public virtual Content Content { get; set; }
        public virtual Site Site { get; set; }

        
    }
}
