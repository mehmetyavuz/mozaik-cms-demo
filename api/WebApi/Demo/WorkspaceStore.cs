using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace WebApi.Demo
{
    /// <summary>
    /// Ziyaretçi çalışma alanlarını yönetir. Her çalışma alanı, şablon veritabanının
    /// bir kopyası ve kendi yükleme klasöründen oluşur; böylece bir ziyaretçinin
    /// yaptığı değişiklik başkasına görünmez.
    /// </summary>
    public class WorkspaceStore
    {
        private readonly ConcurrentDictionary<string, DateTime> _lastSeen = new ConcurrentDictionary<string, DateTime>();
        private readonly object _createLock = new object();
        private readonly DemoOptions _options;
        private readonly ILogger<WorkspaceStore> _logger;

        public WorkspaceStore(StoragePaths paths, IOptions<DemoOptions> options, ILogger<WorkspaceStore> logger)
        {
            Paths = paths;
            _options = options.Value;
            _logger = logger;

            // Çalışma alanları kalıcı değildir: süreç her başladığında sıfırlanır.
            if (Directory.Exists(Paths.WorkspacesDir))
            {
                Directory.Delete(Paths.WorkspacesDir, recursive: true);
            }
            Directory.CreateDirectory(Paths.WorkspacesDir);
        }

        public StoragePaths Paths { get; }

        public int Count => _lastSeen.Count;

        public bool Exists(string id) => id != null && _lastSeen.ContainsKey(id);

        public void Touch(string id) => _lastSeen[id] = DateTime.UtcNow;

        public string DatabasePath(string id) => Path.Combine(Paths.WorkspacesDir, id, "cms.db");

        public string FilesRoot(string id) => Path.Combine(Paths.WorkspacesDir, id, "dosya");

        public string Create()
        {
            lock (_createLock)
            {
                Sweep();
                while (_lastSeen.Count >= _options.MaxWorkspaces)
                {
                    Delete(_lastSeen.OrderBy(x => x.Value).First().Key);
                }

                var id = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
                Directory.CreateDirectory(FilesRoot(id));
                File.Copy(Paths.TemplateDatabase, DatabasePath(id));
                _lastSeen[id] = DateTime.UtcNow;
                _logger.LogInformation("Çalışma alanı açıldı ({Count} aktif)", _lastSeen.Count);
                return id;
            }
        }

        public void Delete(string id)
        {
            if (!_lastSeen.TryRemove(id, out _))
            {
                return;
            }
            try
            {
                Directory.Delete(Path.Combine(Paths.WorkspacesDir, id), recursive: true);
            }
            catch (IOException ex)
            {
                _logger.LogWarning(ex, "Çalışma alanı klasörü silinemedi");
            }
        }

        /// <summary>Süresi dolan çalışma alanlarını siler.</summary>
        public void Sweep()
        {
            var limit = DateTime.UtcNow.AddMinutes(-_options.IdleMinutes);
            foreach (var stale in _lastSeen.Where(x => x.Value < limit).Select(x => x.Key).ToList())
            {
                Delete(stale);
            }
        }

        public long SizeInBytes(string id)
        {
            var dir = new DirectoryInfo(Path.Combine(Paths.WorkspacesDir, id));
            return dir.Exists ? dir.EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length) : 0;
        }
    }
}
