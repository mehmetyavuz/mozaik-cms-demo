using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Block
{
    public class DTOBlockUpdate
    {
        public int Id { get; set; }
        public string LangCode { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public IFormFile ImageUrl { get; set; }
        public string Url { get; set; }
        public bool IsDeleted { get; set; } = false;
        public bool IsPublished { get; set; } = true;
    }
}
