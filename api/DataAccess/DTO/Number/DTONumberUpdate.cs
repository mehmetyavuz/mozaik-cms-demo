using DataAccess.DTO.NumberItem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Number
{
    public class DTONumberUpdate
    {
        public int Id { get; set; }
        public string LangCode { get; set; }
        public int SiteId { get; set; }
        public int Count { get; set; }
        public string Title { get; set; }
        public string TitlePlural { get; set; }
        public int Order { get; set; }
        public bool Status { get; set; }
    }
}
