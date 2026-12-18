using Core.Utilities.Result;
using DataAccess.DTO.Personal;
using System.Collections.Generic;


namespace Business.Abstract
{
    public interface IPersonalService
    {
        public IDataResult<List<DTOPersonal>> GetList(string domain);
       
    }
}
