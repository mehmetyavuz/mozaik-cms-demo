using Core.Utilities.Result;
using DataAccess.DTO.Service;
using DataAccess.DTO.Service.Admin;
using DataAccess.DTO.Site;
using DataAccess.DTO.SliderItem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IServiceService
    {
        public IDataResult<List<DTOService>> Get(string domain, string lang);
        public IDataResult<List<DTOAdminService>> AdminGet(string domain);
        public IResult ServiceAdminCreate(DTOAdminServiceCreate model);
        public IResult ServiceAdminUpdate(DTOAdminServiceUpdate model);
        public IResult ServiceAdminRemove(DTOAdminServiceRemove model);
        public IResult ServiceAdminUpdateOrder(List<DTOAdminServiceUpdateOrder> model);

    }
}
