using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Campaign
{
    public class DTOCampaign
    {
        
        public string Title { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime FinishDate { get; set; }
        public string ImageUrl { get; set; }
        public string Link { get; set; }
    }
}
