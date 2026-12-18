using Core.DataAccess.EF;
using DataAccess.Abstract;
using DataAccess.Concreate.EntityFramework;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concreate
{
    public class EfUserSiteDal: EFEntityRepositoryBase<UserSite>,IUserSiteDal
    {
        public Context Context => _context as Context;
        public EfUserSiteDal(Context context) : base(context)
        {
            context = Context;
        }
        public UserSite AddUserSiteAsSite(int userId, int siteId)
        {
            var result = _context.Set<UserSite>();
            if ((userId != 0 && userId!=null) || (siteId != 0 && siteId!=null))
            {
                result.Add(new UserSite()
                {
                    SiteId = siteId,
                    UserId = userId,
                    Status=true
                });
                _context.SaveChanges();
            }
            return null;
        }
    }
}
