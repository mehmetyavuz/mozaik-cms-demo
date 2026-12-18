using Entity.Concreate;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Media
{
    public class DTOGetMediaContent
    {
        public string Description { get; set; }
        public int Order { get; set; }
        public bool Status { get; set; }
        public IFormFile File { get; set; }
    }
    
}
