using Entity.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Concreate
{
    public class NumberItem:BaseEntity
    {
        public int NumberId { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }
        public int? Count { get; set; }
        public Gender? Gender { get; set; }
        public int Order { get; set; }
        public bool IsExist { get; set; }
        public virtual Number Number { get; set; }

    }

    public enum Gender
    {
        Kız=1,
        Erkek=2

    }
}
