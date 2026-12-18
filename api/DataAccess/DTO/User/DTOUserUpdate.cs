using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.User
{
    public class DTOUserUpdate
    {
        public int Id { get; set; }
        public bool Status { get; set; }
        public Role Role { get; set; }
    }

}
