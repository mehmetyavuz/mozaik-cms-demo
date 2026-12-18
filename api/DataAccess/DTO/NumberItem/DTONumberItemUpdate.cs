using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.NumberItem
{
    public class DTONumberItemUpdate
    {
        public int Id { get; set; }
        public int NumberId { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }
        public int Count { get; set; }
        public Gender Gender { get; set; }
        public int Order { get; set; }
        public bool IsExist { get; set; }
    }
}
