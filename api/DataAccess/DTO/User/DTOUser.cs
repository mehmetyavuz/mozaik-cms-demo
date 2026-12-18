using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO
{
    public class DTOUser
    {

        public int Id { get; set; }
        public string UserName { get; set; }
        public Role Role { get; set; }
        public string Email { get; set; }
        public bool Status { get; set; }
        public List<string> SiteList { get; set; }
        



    }
}
