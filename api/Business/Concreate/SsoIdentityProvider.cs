using Business.Abstract;
using DataAccess.DTO.Auth;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Business.Concreate
{
    /// <summary>
    /// Kurumun merkezi giriş servisine soran sağlayıcı. Adres "Sso:LoginUrl" ayarından okunur.
    /// </summary>
    public class SsoIdentityProvider : IIdentityProvider
    {
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        private readonly string _loginUrl;

        public SsoIdentityProvider(IConfiguration configuration)
        {
            _loginUrl = configuration["Sso:LoginUrl"];
        }

        public async Task<bool> ValidateAsync(string userName, string password)
        {
            if (string.IsNullOrEmpty(_loginUrl))
            {
                return false;
            }

            // Kimlik bilgileri adres satırında değil istek gövdesinde gönderilir.
            using var body = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["username"] = userName ?? "",
                ["password"] = password ?? ""
            });
            using var response = await Http.PostAsync(_loginUrl, body);
            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            var answer = JsonConvert.DeserializeObject<DTOApiLogin>(await response.Content.ReadAsStringAsync());
            return answer != null && answer.isAktif;
        }
    }
}
