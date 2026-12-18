using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Base
{
    public class BaseEntity : IEntity
    {
        
        [Key,Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateUserName { get; set; }
        public DateTime UpdateDate { get; set; }
        public string UpdateUserName { get; set; }
        
        public BaseEntity()
        {
            CreateDate = DateTime.Now;   
        }
    }
}