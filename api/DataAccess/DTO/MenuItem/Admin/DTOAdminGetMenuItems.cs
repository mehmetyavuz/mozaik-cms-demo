using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.MenuItem.Admin
{
   public class DTOAdminGetMenuItems
    {

        public int Id { get; set; }
        public string LangCode { get; set; }
        // Yönetim paneli dil alanını "lang" adıyla gönderir ve okur.
        public string Lang { get => LangCode; set => LangCode = value; }
        public int? ContentId { get; set; }
        public int ParentId { get; set; }
        public string Title { get; set; }
        public bool IsPublished { get; set; } = true;
        public bool IsPassive { get; set; }
        public int Order { get; set; }
        public string Link { get; set; }
        public List<DTOAdminGetMenuItems> Children { get; set; }
        

    }
}

