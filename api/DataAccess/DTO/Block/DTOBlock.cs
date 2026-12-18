

using Microsoft.AspNetCore.Http;

namespace DataAccess.DTO.Block
{
    public class DTOBlock
    {
        
        public string LangCode { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string ImageUrl { get; set; }
        public string Url { get; set; }
        public bool IsDeleted { get; set; } = false;
        public bool IsPublished { get; set; } = true;
    }
}
