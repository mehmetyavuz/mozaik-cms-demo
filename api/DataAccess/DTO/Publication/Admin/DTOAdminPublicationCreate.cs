using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Publication.Admin
{
    public class DTOAdminPublicationCreate
    {
        public string Domain{ get; set; }
        public string LangCode { get; set; }
        // Yönetim paneli dil alanını "lang" adıyla gönderir ve okur.
        public string Lang { get => LangCode; set => LangCode = value; }
        public string Title { get; set; }
        
        public bool IsPublished { get; set; }
        public IFormFile ImageUrl { get; set; }
        public string Link { get; set; }
    }
}
