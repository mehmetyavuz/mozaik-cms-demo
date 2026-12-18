using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Site
{
    public class DTOGetMainPage
    {
        public List<SliderModel> Sliders { get; set; }
        public List<ContentModel> Contents { get; set; }
        public List<CampaignModel> Campaigns { get; set; }
        public List<PublicationModel> Publications { get; set; }
        public List<ServiceModel> Services { get; set; }
        public List<NumberModel> Numbers { get; set; }


    }

    public class NumberModel
    {
        public int Id { get; set; }
        public int Count { get; set; }
        public string Title { get; set; }
        public string TitlePlural { get; set; }
        public string Body { get; set; }
        public List<NumberItemModel> NumberItems { get; set; }

    }
    public class NumberItemModel
    {
        public string Description { get; set; }
        public bool IsExist { get; set; }
        public int? Count { get; set; }
        public Gender? Gender { get; set; }

    }
    public class ServiceModel
    {
        public string ImageUrl { get; set; }
        public string Link { get; set; }
    }

    public class PublicationModel
    {
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public string Link { get; set; }
    }

    public class CampaignModel
    {
        public string Title { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime FinishDate { get; set; }
        public string ImageUrl { get; set; }
        public string Link { get; set; }
    }

    public class SliderModel
    {
        public string Title { get; set; }
        public string Caption { get; set; }
        public string ImageUrl { get; set; }
        public string Link { get; set; }
    }

    public class ContentModel
    {
        public string ExternalLink { get; set; }
        public string Link { get; set; }
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public int Category { get; set; }
        public DateTime PublishDate { get; set; }

        public bool AtTop { get; set; }
    }
}
