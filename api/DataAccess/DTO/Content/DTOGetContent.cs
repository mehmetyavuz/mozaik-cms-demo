using Core.Enums;
using Entity.Concreate;
using Entity.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Content
{
    public class DTOGetContent
    {
        public string Title { get; set; }
        public string Body { get; set; }
        public EnumsCategory? Category { get; set; }
        public EnumsPageType? PageType { get; set; }
        public DateTime PublishDateTime { get; set; }
        public Medias Medias { get; set; }
    }

    public class Medias
    {
        public EnumsMediaType MediaType { get; set; }
        public string MediaUrl { get; set; }
    }
}
