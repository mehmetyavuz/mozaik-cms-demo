using Entity.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Concreate
{
    public class Personal: BaseEntity
    {
        // Kişi dizini kiracıya aittir: her site yalnızca kendi kişilerini görür.
        public int? SiteId { get; set; }
        public string UserName { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string SurName { get; set; }
        public string PhotoUrl { get; set; }
        
    }
}
