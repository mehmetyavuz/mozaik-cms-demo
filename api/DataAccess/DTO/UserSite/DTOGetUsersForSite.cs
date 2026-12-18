using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.UserSite
{
    public class DTOGetUsersForSite
    {
        public string UserName { get; set; }
        public string SiteName { get; set; }
        public int SiteID { get; set; }
        public bool SiteStatus { get; set; }
        public bool UserStatus { get; set; }

        public Role UserRole { get; set; }
    }
}
