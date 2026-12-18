using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.EditorImage
{
    public class DTOGetImageUrl
    {
        //public string Domain { get; set; }
        public int? ContentId { get; set; }
        public IFormFile Upload { get; set; }
    }
}
