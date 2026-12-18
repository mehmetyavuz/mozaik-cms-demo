using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.MenuItem
{
    public class DTOAdminMenuItem
    {
        public int Id { get; set; }
        public int ContentId { get; set; }
        public string LangCode { get; set; }
        public int ParentId { get; set; }
        public string Title { get; set; }
        public string Url{ get; set; }
        public bool IsPublished { get; set; } = true;
        public bool IsPassive { get; set; }
        public int Order { get; set; }
    }

}
