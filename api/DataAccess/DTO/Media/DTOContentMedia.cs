using Entity.Concreate;
using Entity.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Media
{
    public class DTOContentMedia
    {
        public EnumsMediaType MediaType { get; set; }
        public string Description { get; set; }
        public int Order { get; set; }
        public string Path { get; set; }

    }
}
