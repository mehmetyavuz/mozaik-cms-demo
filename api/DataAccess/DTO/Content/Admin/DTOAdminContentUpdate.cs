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
    public class DTOAdminContentUpdate
    {
        public int Id { get; set; }
        public string? LangCode { get; set; }
        // Yönetim paneli dil alanını "lang" adıyla gönderir ve okur.
        public string Lang { get => LangCode; set => LangCode = value; }
        public string? Title { get; set; }
        public string? Body { get; set; }
        public EnumsCategory? Category { get; set; }
        //public DateTime PublishDateTime { get; set; }
        public IFormFile? Image{ get; set; }
        public EnumsPageType? PageType { get; set; }
        public bool? IsPublished { get; set; }
        public int? Order { get; set; }
        public bool? AtTop { get; set; }
        public string? ExternalLink { get; set; }
        public List<DTOGetUpdateMedia>? Medias { get; set; }

    }
}
