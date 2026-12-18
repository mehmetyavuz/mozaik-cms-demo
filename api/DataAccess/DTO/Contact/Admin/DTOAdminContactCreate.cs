using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Contact
{
    public class DTOAdminContactCreate
    {
        public string Domain { get; set; }
        public string LangCode { get; set; }
        // Yönetim paneli dil alanını "lang" adıyla gönderir ve okur.
        public string Lang { get => LangCode; set => LangCode = value; }
        public string Name { get; set; }
        public string Youtube { get; set; }
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
        public string Kep { get; set; }
        public string Email { get; set; }
        public string Twitter { get; set; }
        public string Linkedin { get; set; }
        public string Facebook { get; set; }
        public string Instagram { get; set; }
        public string Map { get; set; }
        public string Address { get; set; }
    }
}
