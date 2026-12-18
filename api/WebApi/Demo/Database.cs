using DataAccess.Concreate.EntityFramework;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;

namespace WebApi.Demo
{
    public static class Database
    {
        public static string ConnectionString(string path)
        {
            return new SqliteConnectionStringBuilder
            {
                DataSource = path,
                Pooling = false
            }.ToString();
        }

        public static Context Open(string path)
        {
            var options = new DbContextOptionsBuilder<Context>().UseSqlite(ConnectionString(path)).Options;
            return new Context(options);
        }

        /// <summary>
        /// Uygulama açılırken veritabanını hazırlar. Demo kurulumunda şablon her açılışta
        /// örnek veriyle baştan kurulur; normal kurulumda yalnızca eksikse oluşturulur.
        /// </summary>
        public static void Prepare(IServiceProvider services, bool demo)
        {
            var paths = services.GetRequiredService<StoragePaths>();
            if (demo && File.Exists(paths.TemplateDatabase))
            {
                File.Delete(paths.TemplateDatabase);
            }

            using var context = Open(paths.TemplateDatabase);
            bool created = context.Database.EnsureCreated();
            if (created && demo)
            {
                DemoSeeder.Seed(context);
            }

            // Çalışma alanı deposu açılışta eski klasörleri temizler.
            services.GetRequiredService<WorkspaceStore>();
        }
    }
}
