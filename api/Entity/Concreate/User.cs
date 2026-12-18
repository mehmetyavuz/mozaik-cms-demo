
using Entity.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Concreate
{
    public class User:BaseEntity
    {
        
        public string UserName { get; set; }
        public string Email { get; set; }
        public Role Role { get; set; }
        public bool Status { get; set; }

        public virtual ICollection<Content> Contents { get; set; }
        public virtual ICollection<UserSite> UserSites { get; set; }
    }

    public enum Role
    {
        Admin = 0,
        Editor = 1
    }
}
