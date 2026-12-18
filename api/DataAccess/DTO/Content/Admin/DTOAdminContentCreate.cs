using Core.Enums;
using DataAccess.DTO.Media;
using Entity.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Content.Admin
{
   public class DTOAdminContentCreate
    {
        public string Domain { get; set; }
        //public int UserId { get; set; }
        public string LangCode { get; set; }
        // Yönetim paneli dil alanını "lang" adıyla gönderir ve okur.
        public string Lang { get => LangCode; set => LangCode = value; }
        public string Title { get; set; }
        public string Body { get; set; }
        public int Order { get; set; }
        public bool AtTop { get; set; }
        //public string Link { get; set; }
        public string ExternalLink { get; set; }
        public IFormFile Image { get; set; }
        public EnumsCategory? Category { get; set; }

        public EnumsPageType PageType { get; set; } = EnumsPageType.Page;
        //public DateTime PublishDateTime { get; set; }
        public bool IsPublished { get; set; } = true;

        public List<DTOGetMediaContent> Medias { get; set; }
    }

}
