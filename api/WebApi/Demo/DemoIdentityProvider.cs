using Business.Abstract;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;

namespace WebApi.Demo
{
    /// <summary>
    /// Demo kurulumunda kurumsal giriş servisinin yerini tutar: yalnızca ayarlardaki
    /// demo parolasını kabul eder. Kullanıcının siteye atanmış olması yine AuthManager'da denetlenir.
    /// </summary>
    public class DemoIdentityProvider : IIdentityProvider
    {
        private readonly DemoOptions _options;

        public DemoIdentityProvider(IOptions<DemoOptions> options)
        {
            _options = options.Value;
        }

        public Task<bool> ValidateAsync(string userName, string password)
        {
            return Task.FromResult(!string.IsNullOrEmpty(password) && password == _options.Password);
        }
    }
}
