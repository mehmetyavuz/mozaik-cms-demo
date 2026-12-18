using Entity.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Concreate
{
    public class SliderItem : BaseEntity
    {
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public string Link { get; set; }
        public bool IsDeleted { get; set; } = false;
        public bool IsPublished { get; set; }
        public int Order { get; set; }
        public string Caption { get; set; }
        public string LangCode { get; set; }
        public int SiteId { get; set; }

        public virtual Site Site { get; set; }
    }
}
