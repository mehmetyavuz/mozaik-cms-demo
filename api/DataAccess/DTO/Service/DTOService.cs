using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Service
{
    public class DTOService
    {
        public string Link { get; set; }
        public string ImageUrl { get; set; }
        public int Order { get; set; }
        public bool IsPublished { get; set; } = true;
    }
}
