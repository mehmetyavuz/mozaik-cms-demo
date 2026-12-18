
using Entity.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Concreate
{
    public class UserSite:BaseEntity
    {
        
        public int UserId { get; set; }
        public int SiteId { get; set; }
        public bool Status { get; set; } = true;

        public virtual User User { get; set; }
        public virtual Site Site { get; set; }
    }
}
