
using Entity.Base;
using Entity.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Concreate
{
    public class Media: BaseEntity
    {
        
        public int ContentId { get; set; }
        public string Description { get; set; }
        public EnumsMediaType MediaType { get; set; }
        public int Order { get; set; }
        public string URL { get; set; }
        public bool Status { get; set; }
        public bool IsDeleted { get; set; }
        public virtual Content Content{ get; set; }
    }

   
}
