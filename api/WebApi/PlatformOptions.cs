using System;

namespace WebApi
{
    /// <summary>
    /// Kiracıların alt alan adlarından yayınlanması. BaseHost verilirse (ör. "cms.example.com") platformun
    /// kendisi bu adreste, her kiracı da "&lt;alan adı&gt;.cms.example.com" adresinde yayınlanır.
    /// Boş bırakılırsa tek adres kullanılır ve kiracı ?site= parametresiyle seçilir.
    /// </summary>
    public class PlatformOptions
    {
        public string BaseHost { get; set; }

        public bool UsesSubdomains => !string.IsNullOrWhiteSpace(BaseHost);

        /// <summary>İstek bir kiracının alt alan adına geldiyse kiracının alan adını, değilse null döner.</summary>
        public string TenantOf(string host)
        {
            if (!UsesSubdomains || string.IsNullOrEmpty(host))
            {
                return null;
            }
            string suffix = "." + BaseHost.Trim().ToLowerInvariant();
            host = host.ToLowerInvariant();
            if (!host.EndsWith(suffix, StringComparison.Ordinal))
            {
                return null;
            }
            string label = host.Substring(0, host.Length - suffix.Length);
            // Yalnızca tek seviye: "a.b.cms.example.com" bir kiracı değildir.
            return label.Length > 0 && !label.Contains('.') ? label : null;
        }

        /// <summary>Çerezlerin platform ve bütün kiracı adreslerinde geçerli olması için alan; tek adreste null.</summary>
        public string CookieDomain => UsesSubdomains ? BaseHost.Trim().ToLowerInvariant() : null;
    }
}
