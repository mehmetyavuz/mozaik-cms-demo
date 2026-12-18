using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Publication.Admin
{
    public class DTOAdminPublication
    {
        public int Id { get; set; }
        public string LangCode { get; set; }
        // Yönetim paneli dil alanını "lang" adıyla gönderir ve okur.
        public string Lang { get => LangCode; set => LangCode = value; }
        public string Title { get; set; }
        public bool IsPublished { get; set; }
        public string ImageUrl { get; set; }
        public string Link { get; set; }
    }
}
