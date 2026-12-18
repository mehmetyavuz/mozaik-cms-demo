using Core.Utilities.Result;
using DataAccess.DTO.Content;
using System.Collections.Generic;

namespace Business.Abstract
{
    /// <summary>Ziyaretçi sitesinin okuma uç noktaları: şablon, liste, arama ve haber akışı.</summary>
    public interface IPublicContentService
    {
        IDataResult<DTOSiteTemplate> GetTemplate(string domain);
        IDataResult<DTOContentPagedList> GetByCategory(string domain, string lang, int category, int take, int pageIndex);
        IDataResult<DTOSearchResult> Search(string domain, string lang, string query, int take, int pageIndex);
        IDataResult<List<DTONewsItem>> GetNewsList(string domain, string lang, int count);
        IDataResult<List<DTONewsCategoryRow>> GetNewsMainPage(string domain, string lang, int count);
    }
}
