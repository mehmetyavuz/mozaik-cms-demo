using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Service.Admin
{
    public class DTOAdminServiceUpdateOrder
    {
        public int Id { get; set; }
        public int Order { get; set; }
    }
}
