using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Service.Admin
{
    public class DTOAdminServiceUpdate
    {
        public int Id { get; set; }
        public string Link { get; set; }
        public IFormFile ImageUrl { get; set; }
        public string LangCode { get; set; }
        // Yönetim paneli dil alanını "lang" adıyla gönderir ve okur.
        public string Lang { get => LangCode; set => LangCode = value; }
        public int? Order { get; set; }
        public bool IsPublished { get; set; } = true;
    }
}
