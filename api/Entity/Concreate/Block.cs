using Entity.Base;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Concreate
{
    public class Block: BaseEntity
    {
        public int ContentId { get; set; }
        public string UserName { get; set; }
        public string SubTitle { get; set; }
        public int Order { get; set; }
        public bool IsDeleted { get; set; }

        public virtual Content Content { get; set; }


    }
}

