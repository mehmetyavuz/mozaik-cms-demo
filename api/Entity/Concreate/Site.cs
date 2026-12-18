using Entity.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Concreate
{
    public class Site : BaseEntity
    {
        public int TemplateId { get; set; }
        public string Domain { get; set; }
        public string Title { get; set; }
        // Sitenin vurgu rengi (#rrggbb): ziyaretçi sitesi temasını bu renkten türetir.
        public string ThemeColor { get; set; }
        public bool Status { get; set; } = true;

        public virtual ICollection<UserSite> UserSites { get; set; }
        public virtual ICollection<Content> Contents { get; set; }
        public virtual ICollection<MenuItem> MenuItem { get; set; }
        public virtual ICollection<Contact> Contacts { get; set; }
        public virtual Template Template { get; set; }
        public virtual ICollection<SliderItem> SliderItems { get; set; }
        public virtual ICollection<Number> Numbers { get; set; }
        public virtual ICollection<Publication> Publications { get; set; }
        public virtual ICollection<Service> Services { get; set; }
        public virtual ICollection<Campaign> Campaigns { get; set; }


    }


}

