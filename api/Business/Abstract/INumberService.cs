using Core.Utilities.Result;
using DataAccess.DTO.Number;
using DataAccess.DTO.Number.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface INumberService
    {
        public IDataResult<List<DTONumber>> GetAll(string domain);
        public IResult NumberCreate(DTONumberCreate model);
        public IResult NumberUpdate(DTONumberUpdate model);
        public IResult NumberRemove(DTONumberRemove model);

        public IDataResult<List<DTOAdminNumber>> AdminGetAll(string domain, string lang);
        public IResult NumberAdminCreate(DTOAdminNumberCreate model);
        public IResult NumberAdminUpdate(DTOAdminNumberUpdate model);
        public IResult NumberAdminRemove(DTONumberRemove model);
        public IResult NumberAdminUpdateOrder(List<DTOAdminNumberUpdateOrder> model);
    }
}
