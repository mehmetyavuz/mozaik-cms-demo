using Entity.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Concreate
{
   public class Number:BaseEntity
    {
        public int SiteId { get; set; }
        public int Count { get; set; }
        public string LangCode { get; set; }
        public string Title{ get; set; }
        public string TitlePlural { get; set; }
        // Sayıya tıklanınca açılan ayrıntı (HTML)
        public string Body { get; set; }
        public int Order { get; set; }
        public bool Status { get; set; }

        public virtual Site Site { get; set; }
        public virtual ICollection<NumberItem> NumberItems { get; set; }

    }
}
