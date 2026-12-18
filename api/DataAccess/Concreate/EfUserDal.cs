using Core.DataAccess.EF;
using DataAccess.Abstract;
using DataAccess.Concreate.EntityFramework;
using DataAccess.DTO;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concreate
{
    public class EfUserDal: EFEntityRepositoryBase<User>,IUserDal
    {
        public Context Context => _context as Context;

        public EfUserDal(Context context) : base(context)
        {
            context = Context;

        }

        public List<Site> GetUsersSites(int Id)
        {
            var result = from sites in Context.Sites
                         join usersites in Context.UserSites on sites.Id equals usersites.SiteId
                         join users in Context.Users on usersites.UserId equals users.Id
                         where users.Id==Id
                         select new Site
                         {
                             Domain=sites.Domain
                         };

            return result.ToList();
        }
    }
}
