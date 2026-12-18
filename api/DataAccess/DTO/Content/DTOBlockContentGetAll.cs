using DataAccess.DTO.Block;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Content
{
    public class DTOBlockContentGetAll
    {
        public string Title { get; set; }
        public string LangCode { get; set; }
        public List<DTOBlockListUpdate> BlockList { get; set; }
    }
}
