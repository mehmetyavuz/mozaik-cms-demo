using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Content.Admin
{
    public class DTOAdminMenuItemGetContentList
    {
        public int ContentId { get; set; }
        public string Title { get; set; }
        public string Slug { get; set; }
    }
}
