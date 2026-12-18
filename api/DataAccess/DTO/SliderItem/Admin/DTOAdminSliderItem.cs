using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.SliderItem.Admin
{
    public class DTOAdminSliderItem
    {
        public int Id { get; set; }
        public string LangCode { get; set; }
        // Yönetim paneli dil alanını "lang" adıyla gönderir ve okur.
        public string Lang { get => LangCode; set => LangCode = value; }
        public string Title { get; set; }
        public string Caption { get; set; }
        public string ImageUrl { get; set; }
        public string Link { get; set; }
        public bool IsPublished { get; set; } = true;
        public int Order { get; set; }
    }
}
