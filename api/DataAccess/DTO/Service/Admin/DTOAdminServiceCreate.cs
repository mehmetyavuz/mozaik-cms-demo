using Core.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Service.Admin
{
    public class DTOAdminServiceCreate
    {
        public string Domain { get; set; }
        public string Link { get; set; }
        public IFormFile ImageUrl { get; set; }
        public int Order { get; set; }
        public string LangCode { get; set; }
        // Yönetim paneli dil alanını "lang" adıyla gönderir ve okur.
        public string Lang { get => LangCode; set => LangCode = value; }
        public bool IsPublished { get; set; } = true;
    }

    
}
