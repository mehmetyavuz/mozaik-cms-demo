using Core.DataAccess;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Abstract
{
    public interface IUserSiteDal:IEntityRepository<UserSite>
    {
        public UserSite AddUserSiteAsSite(int UserId, int SiteId);
    }
}
