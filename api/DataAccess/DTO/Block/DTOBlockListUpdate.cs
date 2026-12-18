using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Block
{
    public class DTOBlockListUpdate
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string SubTitle { get; set; }
        public int Order { get; set; }
    }
}
