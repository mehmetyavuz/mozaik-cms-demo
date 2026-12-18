namespace WebApi.Demo
{
    public class DemoOptions
    {
        public bool Enabled { get; set; }

        /// <summary>Örnek veriyle gelen yönetici hesabı.</summary>
        public string UserName { get; set; } = "demo";
        public string Password { get; set; } = "demo";

        /// <summary>Bu kadar dakika istek gelmeyen çalışma alanı silinir.</summary>
        public int IdleMinutes { get; set; } = 60;

        /// <summary>Aynı anda tutulan en fazla çalışma alanı; dolunca en eskisi silinir.</summary>
        public int MaxWorkspaces { get; set; } = 40;

        /// <summary>Bir çalışma alanının diskte kaplayabileceği en fazla yer.</summary>
        public int MaxWorkspaceMb { get; set; } = 20;
    }
}
