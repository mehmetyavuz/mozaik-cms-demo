using Entity.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Concreate
{
    public class Campaign: BaseEntity
    {
        public int SiteId { get; set; }
        public string Title { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime FinishDate { get; set; }
        public bool IsDeleted { get; set; } = false;
        public bool IsPublished { get; set; }
        public string ImageUrl { get; set; }
        public string Link { get; set; }
        public string LangCode { get; set; }

        public virtual Site Site { get; set; }
        
    }
}
