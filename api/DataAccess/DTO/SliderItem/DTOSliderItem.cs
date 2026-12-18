using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.SliderItem
{
    public class DTOSliderItem
    {
        
        public string Title { get; set; }
        public string Caption { get; set; }
        public string ImageUrl { get; set; }
        public string Link { get; set; }
    }
}
