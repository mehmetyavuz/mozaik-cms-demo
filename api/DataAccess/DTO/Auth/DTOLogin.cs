using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Auth
{
    public class DTOLogin
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Domain { get; set; }

        
    }
}
