using DataAccess.DTO.Block;
using Entity.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Content
{
    public class DTOBLockContentCreate
    {

        public string Domain { get; set; }
        public string Title { get; set; }
        public string LangCode { get; set; }
        // Yönetim paneli dil alanını "lang" adıyla gönderir ve okur.
        public string Lang { get => LangCode; set => LangCode = value; }
        public bool IsPublished { get; set; }
        public EnumsPageType PageType { get; set; }
        public List<DTOBlockList> BlockList { get; set; }
    }
}
