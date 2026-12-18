using AutoMapper;
using DataAccess.DTO;
using DataAccess.DTO.Service;
using DataAccess.DTO.Site;
using DataAccess.DTO.SliderItem;
using DataAccess.DTO.Campaign;
using DataAccess.DTO.Contact;
using DataAccess.DTO.User;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.DTO.Template;
using DataAccess.DTO.MenuItem;
using DataAccess.DTO.Content;
using DataAccess.DTO.Media;
using DataAccess.DTO.Publication;
using DataAccess.DTO.Number;
using DataAccess.DTO.NumberItem;
using DataAccess.DTO.Block;
using DataAccess.DTO.Contact.Admin;
using DataAccess.DTO.SliderItem.Admin;
using DataAccess.DTO.Publication.Admin;
using DataAccess.DTO.Service.Admin;
using DataAccess.DTO.MenuItem.Admin;
using DataAccess.DTO.Content.Admin;
using DataAccess.DTO.EditorImage;

namespace DataAccess.Automapper
{
    public class AutoMapperProfile:Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<DTOAdminMenuItem, MenuItem>();
            CreateMap<MenuItem, DTOAdminMenuItem>(); 
            CreateMap<DTOAdminGetMenuItems, MenuItem>();
            CreateMap<MenuItem, DTOAdminGetMenuItems>();
            CreateMap<DTOAdminMenuItemCreate, MenuItem>();
            CreateMap<MenuItem, DTOAdminMenuItemCreate>();
            CreateMap<DTOAdminMenuItemUpdate, MenuItem>();
            CreateMap<MenuItem, DTOAdminMenuItemUpdate>();

            CreateMap<EditorImage, DTOGetImageUrl>();
            CreateMap<DTOGetImageUrl, EditorImage>();

            CreateMap<User, DTOUser>();
            CreateMap<DTOUser,User>();
            CreateMap<User, DTOUserUpdate>();
            CreateMap<DTOUserUpdate, User>();

            CreateMap<DTOSiteCreate, Site>();
            CreateMap<Site, DTOSiteCreate>();
            CreateMap<DTOSiteUpdate, Site>();
            CreateMap<Site, DTOSiteUpdate>();
            CreateMap<DTOSite, Site>();
            CreateMap<Site, DTOSite>();
            
            CreateMap<DTOAdminService, Service>();
            CreateMap<Service, DTOAdminService>();
            CreateMap<DTOService, Service>();
            CreateMap<Service, DTOService>();
            CreateMap<DTOAdminServiceCreate, Service>();
            CreateMap<Service, DTOAdminServiceCreate>();
            CreateMap<DTOAdminServiceUpdate, Service>();
            CreateMap<Service, DTOAdminServiceUpdate>();
            CreateMap<DTOAdminServiceRemove, Service>();
            CreateMap<Service, DTOAdminServiceRemove>();

            CreateMap<DTOCampaign, Campaign>();
            CreateMap<Campaign, DTOCampaign>();
            CreateMap<DTOAdminCampaignCreate, Campaign>();
            CreateMap<Campaign, DTOAdminCampaignCreate>();
            CreateMap<DTOAdminCampaignUpdate, Campaign>();
            CreateMap<Campaign, DTOAdminCampaignUpdate>();
            CreateMap<DTOCampaignRemove, Campaign>();
            CreateMap<Campaign, DTOCampaignRemove>();

            CreateMap<DTOTemplate, Template>();
            CreateMap<Template, DTOTemplate>();
            CreateMap<DTOTemplateCreate, Template>();
            CreateMap<Template, DTOTemplateCreate>();
            CreateMap<DTOTemplateUpdate, Template>();
            CreateMap<Template, DTOTemplateUpdate>();

            CreateMap<DTOSliderItem, SliderItem>();
            CreateMap<SliderItem, DTOSliderItem>();
            CreateMap<DTOAdminSliderItem, SliderItem>();
            CreateMap<SliderItem, DTOAdminSliderItem>();
            CreateMap<DTOAdminSliderItemCreate, SliderItem>();
            CreateMap<SliderItem, DTOAdminSliderItemCreate>();
            CreateMap<DTOAdminSliderItemUpdate, SliderItem>();
            CreateMap<SliderItem, DTOAdminSliderItemUpdate>();
            CreateMap<DTOAdminSliderItemUpdateOrder, SliderItem>();
            CreateMap<SliderItem, DTOAdminSliderItemUpdateOrder>();

            CreateMap<DTOContact, Contact>();
            CreateMap<Contact, DTOContact>();
            CreateMap<DTOAdminContact, Contact>();
            CreateMap<Contact, DTOAdminContact>();
            CreateMap<DTOAdminContactCreate, Contact>();
            CreateMap<Contact, DTOAdminContactCreate>();
            CreateMap<DTOAdminContactUpdate, Contact>();
            CreateMap<Contact, DTOAdminContactUpdate>();

            CreateMap<DTOAdminContent, Content>();
            CreateMap<Content, DTOAdminContent>();

            CreateMap<DTOGetContentMedia, Content>();
            CreateMap<Content, DTOGetContentMedia>();
            CreateMap<DTOAdminContentCreate, Content>();
            CreateMap<Content, DTOAdminContentCreate>();
            CreateMap<DTOBLockContentCreate, Content>();
            CreateMap<Content, DTOBLockContentCreate>();
            CreateMap<DTOBLockContentUpdate, Content>();
            CreateMap<Content, DTOBLockContentUpdate>();
            CreateMap<DTOAdminContentUpdate, Content>();
            CreateMap<Content, DTOAdminContentUpdate>();
            CreateMap<DTOAdminContentRemove, Content>();
            CreateMap<Content, DTOAdminContentRemove>();


            CreateMap<DTOMedia, Media>();
            CreateMap<Media, DTOMedia>();
            CreateMap<DTOGetMediaContent, Media>();
            CreateMap<Media, DTOGetMediaContent>();
            CreateMap<DTOMediaCreate, Media>();
            CreateMap<Media, DTOMediaCreate>();
            CreateMap<DTOMediaUpdate, Media>();
            CreateMap<Media, DTOMediaUpdate>();
            CreateMap<DTOMediaRemove, Media>();
            CreateMap<Media, DTOMediaRemove>();
            CreateMap<DTOGetUpdateMedia, Media>();
            CreateMap<Media, DTOGetUpdateMedia>();

            CreateMap<DTOAdminPublication, Publication>();
            CreateMap<Publication, DTOAdminPublication>();
            CreateMap<DTOAdminPublicationCreate, Publication>();
            CreateMap<Publication, DTOAdminPublicationCreate>();
            CreateMap<DTOAdminPublicationUpdate, Publication>();
            CreateMap<Publication, DTOAdminPublicationUpdate>();
            CreateMap<DTOAdminPublicationRemove, Publication>();
            CreateMap<Publication, DTOAdminPublicationRemove>();

            CreateMap<DTONumber, Number>();
            CreateMap<Number, DTONumber>();
            CreateMap<DTONumberCreate, Number>();
            CreateMap<Number, DTONumberCreate>();
            CreateMap<DTONumberUpdate, Number>();
            CreateMap<Number, DTONumberUpdate>();
            CreateMap<DTONumberRemove, Number>();
            CreateMap<Number, DTONumberRemove>();

            CreateMap<DTONumberItem, NumberItem>();
            CreateMap<NumberItem, DTONumberItem>();
            CreateMap<DTONumberItemCreate, NumberItem>();
            CreateMap<NumberItem, DTONumberItemCreate>();
            CreateMap<DTONumberItemUpdate, NumberItem>();
            CreateMap<NumberItem, DTONumberItemUpdate>();
            CreateMap<DTONumberItemRemove, NumberItem>();
            CreateMap<NumberItem, DTONumberItemRemove>();


            CreateMap<DTOBlock, Block>();
            CreateMap<Block, DTOBlock>();
            CreateMap<DTOBlockCreate, Block>();
            CreateMap<Block, DTOBlockCreate>();
            CreateMap<DTOBlockList, Block>();
            CreateMap<Block, DTOBlockList>();
            CreateMap<DTOBlockListUpdate, Block>();
            CreateMap<Block, DTOBlockListUpdate>();
            CreateMap<DTOBlockUpdate, Block>();
            CreateMap<Block, DTOBlockUpdate>();
            CreateMap<DTOBlockRemove, Block>();
            CreateMap<Block, DTOBlockRemove>();




        }
    }
}
