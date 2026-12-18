using Core.Enums;
using Entity.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Content
{
    public class DTOGetContentByCriteria
    {
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public string Link { get; set; }
        public IFormFile ImageUrl { get; set; }
        public EnumsPageType PageType { get; set; }
        public EnumsCategory Category { get; set; }
        public DateTime PublishDateTime { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsPublished { get; set; }
    }
}
