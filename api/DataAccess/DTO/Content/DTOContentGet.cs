using Core.Enums;
using DataAccess.DTO.Media;
using Entity.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Content
{
    public class DTOContentGet
    {
        public string Title { get; set; }
        public string Body { get; set; }
        public string ImageUrl{ get; set; }
        public EnumsPageType PageType { get; set; }
        public EnumsCategory Category { get; set; }
        public List<DTOContentMedia> Medias { get; set; }
        // Blok tipindeki sayfalarda kişi kartları
        public List<DTOContentBlockCard> Blocks { get; set; }
    }

    public class DTOContentBlockCard
    {
        public string FullName { get; set; }
        public string SubTitle { get; set; }
        public string Link { get; set; }
        public string PhotoUrl { get; set; }
    }
}
