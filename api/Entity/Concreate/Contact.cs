
using Entity.Base;


namespace Entity.Concreate
{
    public class Contact:BaseEntity
    {
        
        public int SiteId { get; set; }
        public string Name { get; set; }
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
        public string Email { get; set; }
        public string Twitter { get; set; }
        public string Youtube { get; set; }
        public string Facebook { get; set; }
        public string Kep{ get; set; }
        public string Instagram { get; set; }
        public string Linkedin { get; set; }
        public string Map { get; set; }
        public string Address { get; set; }
        public string LangCode { get; set; }

        public virtual Site Site { get; set; }
        

    }
}
