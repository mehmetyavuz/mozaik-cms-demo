using Core.Utilities.Workspace;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Threading.Tasks;

namespace WebApi.Demo
{
    /// <summary>
    /// /dosya/... adresindeki yüklenmiş dosyaları sunar. Önce ziyaretçinin kendi
    /// klasörüne, sonra örnek içerikle gelen görsellere bakar; böylece bir
    /// ziyaretçinin yüklediği dosya yalnızca kendisine görünür.
    /// </summary>
    public static class FileEndpoint
    {
        private static readonly FileExtensionContentTypeProvider ContentTypes = new FileExtensionContentTypeProvider();

        public static async Task Serve(HttpContext context, string relativePath)
        {
            var workspace = context.RequestServices.GetRequiredService<IWorkspaceContext>();
            var paths = context.RequestServices.GetRequiredService<StoragePaths>();

            string file = Resolve(workspace.FilesRoot, relativePath) ?? Resolve(paths.SeedFilesDir, relativePath);
            if (file == null)
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                return;
            }

            if (!ContentTypes.TryGetContentType(file, out var contentType))
            {
                contentType = "application/octet-stream";
            }

            // Görsel ve PDF dışındaki her şey indirilir; yüklenen bir HTML dosyası tarayıcıda çalışmaz.
            bool inline = contentType.StartsWith("image/", StringComparison.Ordinal) || contentType == "application/pdf";
            if (contentType == "image/svg+xml" && !file.StartsWith(paths.SeedFilesDir, StringComparison.Ordinal))
            {
                inline = false;
            }
            if (!inline)
            {
                context.Response.Headers["Content-Disposition"] = "attachment";
            }
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            context.Response.Headers["Cache-Control"] = "private, max-age=300";
            context.Response.ContentType = contentType;
            await context.Response.SendFileAsync(file);
        }

        // Kökün dışına çıkan yolları (../) reddeder.
        private static string Resolve(string root, string relativePath)
        {
            var full = Path.GetFullPath(Path.Combine(root, relativePath));
            var rootWithSeparator = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            return full.StartsWith(rootWithSeparator, StringComparison.Ordinal) && File.Exists(full) ? full : null;
        }
    }
}
