using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.MenuItem.Admin
{
    public class DTOAdminMenuItemUpdateOrder
    {

        public int Id { get; set; }
        public int ParentId { get; set; }
        public int Order { get; set; }
    }
}
