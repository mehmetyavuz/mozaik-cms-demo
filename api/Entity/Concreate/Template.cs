using Entity.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Concreate
{
    public class Template:BaseEntity
    {
        public string Name { get; set; }

        public virtual ICollection<Site> Sites { get; set; }
    }
}
