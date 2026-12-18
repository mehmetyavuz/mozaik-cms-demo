using System.Threading.Tasks;

namespace Business.Abstract
{
    /// <summary>
    /// Kullanıcı adı ve parolayı doğrulayan dış kimlik kaynağı.
    /// CMS parola saklamaz; yalnızca kullanıcının hangi siteyi yönetebileceğini bilir.
    /// </summary>
    public interface IIdentityProvider
    {
        Task<bool> ValidateAsync(string userName, string password);
    }
}
