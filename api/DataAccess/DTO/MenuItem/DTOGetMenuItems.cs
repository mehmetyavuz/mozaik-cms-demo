using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.MenuItem
{
   public class DTOGetMenuItems
    {
        public string Title { get; set; }
        public string Link { get; set; }
        public List<DTOGetMenuItems> Children { get; set; }
        public bool  IsPassive{ get; set; }

    }
}

