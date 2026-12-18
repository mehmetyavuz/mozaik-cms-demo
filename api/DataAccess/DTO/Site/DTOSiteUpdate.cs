using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Site
{
    public class DTOSiteUpdate
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Domain { get; set; }
        public string ThemeColor { get; set; }
        public int TemplateId { get; set; }
        public bool Status { get; set; }

        
        public List<UserModel> Users { get; set; }
    }
}
