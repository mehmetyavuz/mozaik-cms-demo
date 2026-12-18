using System.IO;

namespace WebApi.Demo
{
    /// <summary>Veritabanı ve dosya deposunun diskteki yerleri.</summary>
    public class StoragePaths
    {
        public StoragePaths(string dataDir, string seedFilesDir)
        {
            DataDir = Path.GetFullPath(dataDir);
            SeedFilesDir = Path.GetFullPath(seedFilesDir);
            Directory.CreateDirectory(DataDir);
            Directory.CreateDirectory(Path.Combine(DataDir, "dosya"));
        }

        public string DataDir { get; }

        /// <summary>Örnek içerikle birlikte gelen, salt okunur görseller.</summary>
        public string SeedFilesDir { get; }

        /// <summary>Tek kurulumda kullanılan (ve demo için şablon olan) veritabanı.</summary>
        public string TemplateDatabase => Path.Combine(DataDir, "cms.db");

        /// <summary>Çalışma alanı olmadan yüklenen dosyaların kökü.</summary>
        public string FilesRoot => Path.Combine(DataDir, "dosya");

        public string WorkspacesDir => Path.Combine(DataDir, "ws");
    }
}
