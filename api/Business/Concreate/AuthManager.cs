using Business.Abstract;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using Core.Utilities.Security.JWT;
using DataAccess.Abstract;
using DataAccess.DTO.Auth;
using Entity.Concreate;
using System.Threading.Tasks;

namespace Business.Concreate
{
    public class AuthManager : IAuthService
    {
        private readonly IIdentityProvider _identityProvider;
        private readonly ITokenHelper _tokenHelper;
        private readonly IUserSiteService _userSiteService;
        private readonly IUserDal _userDal;

        public AuthManager(IIdentityProvider identityProvider, ITokenHelper tokenHelper, IUserSiteService userSiteService, IUserDal userDal)
        {
            _identityProvider = identityProvider;
            _tokenHelper = tokenHelper;
            _userSiteService = userSiteService;
            _userDal = userDal;
        }

        public async Task<IDataResult<AccessToken>> Login(DTOLogin login)
        {
            if (login == null || string.IsNullOrWhiteSpace(login.UserName))
            {
                return new ErrorDataResult<AccessToken>(null, Messages.AuthError);
            }

            // 1) Kimlik dış kaynakta doğrulanır.
            if (!await _identityProvider.ValidateAsync(login.UserName, login.Password))
            {
                return new ErrorDataResult<AccessToken>(null, Messages.AuthError);
            }

            // 2) Site belirtilmemişse platform yönetimine giriş istenmiştir: yalnızca aktif yöneticiler girebilir.
            //    Bu token hiçbir siteye bağlı değildir.
            if (string.IsNullOrWhiteSpace(login.Domain))
            {
                var admin = _userDal.Get(x => x.UserName == login.UserName && x.Status && x.Role == Role.Admin);
                if (admin == null)
                {
                    return new ErrorDataResult<AccessToken>(null, Messages.AuthError);
                }
                return new SuccessDataResult<AccessToken>(_tokenHelper.CreateToken(admin.UserName, "", admin.Role.ToString()), Messages.AuthSuccess);
            }

            // 3) Kullanıcının bu siteye atanmış ve ikisinin de aktif olması gerekir.
            var userSite = _userSiteService.GetSitesForUser(login.UserName, login.Domain).Data;
            if (userSite == null || userSite.UserName == null || userSite.UserStatus == false || userSite.SiteStatus == false)
            {
                return new ErrorDataResult<AccessToken>(null, Messages.AuthError);
            }

            var accessToken = _tokenHelper.CreateToken(userSite.UserName, login.Domain, userSite.UserRole.ToString());
            return new SuccessDataResult<AccessToken>(accessToken, Messages.AuthSuccess);
        }
    }
}
