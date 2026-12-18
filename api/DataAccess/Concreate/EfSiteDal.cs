using Core.DataAccess.EF;
using DataAccess.Abstract;
using DataAccess.Concreate.EntityFramework;
using Entity.Concreate;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concreate
{
    public class EfSiteDal : EFEntityRepositoryBase<Site>, ISiteDal
    {

        public Context Context => _context as Context;
        public EfSiteDal(Context context) : base(context)
        {
            context = Context;
        }

        //public List<DTO.Site.DTOGetMainPage> GetMainPage(string domain, string lang)
        //{
        //    var result = from sites in Context.Sites
        //                 join contents in Context.Contents on sites.Id equals contents.SiteId
        //                 join sliders in Context.SliderItems on sites.Id equals sliders.SiteId
        //                 where (sites.Domain == domain && contents.LangCode == lang && sliders.LangCode == lang)
                         
        //                 select new DTO.Site.DTOGetMainPage
        //                 {
        //                     SliderTitle = sliders.Title,
        //                     SliderCaption = sliders.Caption,
        //                     SliderImageUrl = sliders.ImageUrl,
        //                     SliderUrl = sliders.Url,
        //                     ContentId = contents.Id,
        //                     ContentAtTop = contents.AtTop,
        //                     ContentCategor = contents.Category.ToString(),
        //                     ContentOrder = contents.Order,
        //                     ContentPublishDate = contents.PublishDateTime,
        //                     ContentTitle = contents.Title
        //                 };
        //    return result.ToList();
        //}

    
    }
}
