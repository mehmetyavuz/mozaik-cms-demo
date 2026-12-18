using Business.Abstract;
using Core.Utilities.Workspace;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Linq;

namespace Business.Concreate
{
    public class FileManager : IFileService
    {
        private readonly IWorkspaceContext _workspace;

        public FileManager(IWorkspaceContext workspace)
        {
            _workspace = workspace;
        }

        public string FileSave(IFormFile file, string filePath, string entityName)
        {
            if (file != null)
            {
                // Uzantı istemciden gelir; yalnızca dosya adının son parçası alınır.
                var fileFormat = Path.GetExtension(Path.GetFileName(file.FileName)).ToLowerInvariant();
                string fileName = entityName + "_" + Guid.NewGuid().ToString() + fileFormat;
                string path = Path.Combine(filePath, fileName);
                using (var stream = File.Create(path))
                {
                    file.CopyTo(stream);
                }
                return RelativeToRoot(path);
            }
            return null;
        }

        public string ImagePath(string domain)
        {
            string date = DateTime.Now.ToString("MM") + "-" + DateTime.Now.ToString("yyyy");
            return EnsureFolder(domain, date);
        }

        public string EditorImagePath(string domain)
        {
            return EnsureFolder(domain, "editor-images");
        }

        private string EnsureFolder(string domain, string folder)
        {
            var path = Path.Combine(_workspace.FilesRoot, SafeSegment(domain), folder);
            Directory.CreateDirectory(path);
            return path;
        }

        // Alan adı istekten geldiği için klasör adı olarak kullanılmadan önce süzülür.
        private static string SafeSegment(string value)
        {
            var cleaned = new string((value ?? "").ToLowerInvariant()
                .Where(c => (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '-' || c == '_')
                .ToArray());
            return cleaned.Length == 0 ? "site" : cleaned;
        }

        // Kaydedilen dosyanın depo köküne göre yolu (ör. "site/08-2022/content_x.png").
        private string RelativeToRoot(string path)
        {
            return Path.GetRelativePath(_workspace.FilesRoot, path).Replace('\\', '/');
        }
    }
}
