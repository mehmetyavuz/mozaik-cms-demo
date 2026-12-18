using Core.Utilities.Result;
using Core.Utilities.Security.JWT;
using DataAccess.DTO.Auth;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IAuthService
    {
        public Task<IDataResult<AccessToken>> Login(DTOLogin login);
        //public IDataResult<AccessToken> CreateAccessToken(string username, int SiteId);
    }
}
