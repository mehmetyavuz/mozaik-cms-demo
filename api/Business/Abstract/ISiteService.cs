using Core.Utilities.Result;
using DataAccess.DTO.Site;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface ISiteService
    {
        public IDataResult<List<DTOSite>> GetAll();
        public IResult SiteCreate(DTOSiteCreate model);
        public IResult SiteUpdate(DTOSiteUpdate model);

        public IDataResult<DTOTemplatesofSite> GetTemplate(string domain);

        public IDataResult<DTOGetMainPage> GetMainPage(string domain, string lang, int sliderLimit, int contentLimit);



        
    }
}
