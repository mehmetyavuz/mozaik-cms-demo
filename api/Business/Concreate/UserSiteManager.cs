using Business.Abstract;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.DTO.UserSite;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concreate
{
    public class UserSiteManager : IUserSiteService
    {
        private readonly IUserSiteDal _userSiteDal;
        private readonly ISiteDal _siteDal;
        private readonly IUserDal _userDal;
        public UserSiteManager(IUserSiteDal userSiteDal, ISiteDal siteDal, IUserDal userDal)
        {
            _userSiteDal = userSiteDal;
            _siteDal = siteDal;
            _userDal = userDal;
        }
        public IDataResult<List<UserSite>> GetAllUserSites()
        {
            var userSites = _userSiteDal.GetAll();
            if (userSites.Count > 0)
            {
                return new SuccessDataResult<List<UserSite>>(userSites);
            }
            return new ErrorDataResult<List<UserSite>>(null, Messages.InUserSiteNotFound);
        }

        public IDataResult<List<DTOGetUsersForSite>> GetUsersForSite(string siteDomain)
        {
            var query = (from s in _siteDal.GetAll()
                         join us in _userSiteDal.GetAll() on s.Id equals us.SiteId
                         join u in _userDal.GetAll() on us.UserId equals u.Id
                         where s.Domain == siteDomain
                         select new DTOGetUsersForSite
                         {
                             UserName = u.UserName,
                             SiteName = s.Domain,
                             SiteStatus = s.Status,
                             UserStatus = u.Status,
                             UserRole = u.Role

                         }).ToList();
            return new SuccessDataResult<List<DTOGetUsersForSite>>(query);
        }

        public IDataResult<DTOGetUsersForSite> GetSitesForUser(string userName, string domain)
        {
            var query = (from s in _siteDal.GetAll()
                         join us in _userSiteDal.GetAll() on s.Id equals us.SiteId
                         join u in _userDal.GetAll() on us.UserId equals u.Id
                         where u.UserName == userName && s.Domain == domain
                         select new DTOGetUsersForSite
                         {
                             UserName = u.UserName,
                             SiteName = s.Domain,
                             SiteStatus = s.Status,
                             UserStatus = u.Status,
                             UserRole = u.Role,
                             SiteID = s.Id

                         }).SingleOrDefault();
            return new SuccessDataResult<DTOGetUsersForSite>(query);
        }
    }
}
