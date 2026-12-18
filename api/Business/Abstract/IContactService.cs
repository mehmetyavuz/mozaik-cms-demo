using Core.Utilities.Result;
using DataAccess.DTO.Contact;
using DataAccess.DTO.Contact.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IContactService
    {
        public IDataResult<DTOContact> Get(string domain,string lang);
        public IDataResult<DTOAdminContact> GetAdmin(string domain, string lang);
        public IResult AdminContactCreate(DTOAdminContactCreate model);
        public IResult ContactUpdate(DTOAdminContactUpdate model);
    }
}
