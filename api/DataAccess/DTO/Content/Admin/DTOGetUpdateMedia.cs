using Entity.Concreate;
using Entity.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Content.Admin
{
    public class DTOGetUpdateMedia
    {
        public int Id { get; set; }
        public EnumsMediaType MediaType { get; set; }
        public string Description { get; set; }
        public int Order { get; set; }
        public bool Status { get; set; }
        public IFormFile File { get; set; }
    }
}
