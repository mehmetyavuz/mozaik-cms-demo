using Core.Utilities.Result;
using DataAccess.DTO.UserSite;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IUserSiteService
    {
        public IDataResult<DTOGetUsersForSite> GetSitesForUser(string userName, string domain);
        public IDataResult<List<DTOGetUsersForSite>> GetUsersForSite(string siteDomain);

        public IDataResult<List<UserSite>> GetAllUserSites();
     }
}
