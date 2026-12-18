using Entity.Concreate;
using Entity.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Media
{
    public class DTOMediaUpdate
    {
        public int Id { get; set; }
        public int ContentId { get; set; }
        public EnumsMediaType MediaType { get; set; }
        public string Url { get; set; }
        public bool Status { get; set; }
    }
}
