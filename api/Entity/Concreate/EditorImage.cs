using Entity.Base;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Concreate
{
   public class EditorImage:BaseEntity
    {
        public string Domain { get; set; }
        public int? ContentId { get; set; }
        public string Image { get; set; }

        public string Url{ get; set; }

        public virtual Content Content { get; set; }

    }
}
