using Core.Utilities.Messages;
using Business.Abstract;
using Business.Concreate;
using Core.Utilities.Security;
using Core.Utilities.Security.Encrption;
using Core.Utilities.Security.JWT;
using Core.Utilities.Workspace;
using DataAccess.Automapper;
using DataAccess.Concreate.EntityFramework;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.IO;
using System.Security.Cryptography;
using WebApi.Demo;

namespace WebApi
{
    public class Startup
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment environment)
        {
            Configuration = configuration;
            Environment = environment;

            // İmza anahtarı ayarlarda yoksa süreç başına rastgele üretilir (koda gömülü anahtar yok).
            if (string.IsNullOrWhiteSpace(Configuration["TokenOptions:SecurityKey"]))
            {
                Configuration["TokenOptions:SecurityKey"] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
            }
        }

        public IConfiguration Configuration { get; }
        public IWebHostEnvironment Environment { get; }

        private bool DemoEnabled => Configuration.GetValue<bool>("Demo:Enabled");

        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<DemoOptions>(Configuration.GetSection("Demo"));
            services.Configure<PlatformOptions>(Configuration.GetSection("Platform"));
            services.AddHttpContextAccessor();

            // Depolama: veritabanı ve yüklenen dosyalar
            var dataDir = Path.Combine(Environment.ContentRootPath, Configuration["Storage:DataDir"] ?? "data");
            var seedFilesDir = Path.Combine(Environment.ContentRootPath, "SeedFiles");
            services.AddSingleton(new StoragePaths(dataDir, seedFilesDir));
            services.AddSingleton<WorkspaceStore>();
            services.AddScoped<IWorkspaceContext, RequestWorkspaceContext>();
            services.AddScoped<ICurrentUser, CurrentUser>();

            services.AddDbContext<Context>((provider, options) =>
                options.UseSqlite(Database.ConnectionString(provider.GetRequiredService<IWorkspaceContext>().DatabasePath)));

            // Kimlik doğrulama kaynağı: demo kurulumunda sabit hesap, aksi halde kurumsal giriş servisi
            if (DemoEnabled)
            {
                services.AddScoped<IIdentityProvider, DemoIdentityProvider>();
            }
            else
            {
                services.AddScoped<IIdentityProvider, SsoIdentityProvider>();
            }

            services.AddControllers(options => options.Filters.Add<LocalizeMessagesFilter>());
            services.AddAutoMapper(typeof(AutoMapperProfile));
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "CMS API", Version = "v1" });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "POST /login yanıtındaki token"
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            var tokenOptions = Configuration.GetSection("TokenOptions").Get<TokenOptions>();
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidIssuer = tokenOptions.Issuer,
                    ValidAudience = tokenOptions.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = SecurityKeyHelper.CreateSecurityKey(tokenOptions.SecurityKey)
                };
            });
            services.AddAuthorization();

            services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
                options.KnownNetworks.Clear();
                options.KnownProxies.Clear();
            });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            Database.Prepare(app.ApplicationServices, DemoEnabled);

            app.UseForwardedHeaders();
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            if (DemoEnabled)
            {
                app.UseMiddleware<WorkspaceMiddleware>();
            }

            // API: /api altında
            app.Map("/api", api =>
            {
                api.UseSwagger();
                api.UseSwaggerUI(c => c.SwaggerEndpoint("v1/swagger.json", "CMS API v1"));
                api.UseRouting();
                api.UseAuthentication();
                api.Use(RequireTokenForWrites);
                api.UseAuthorization();
                api.UseEndpoints(endpoints => endpoints.MapControllers());
            });

            // Yüklenen dosyalar: /dosya altında
            app.Map("/dosya", files => files.Run(context =>
                FileEndpoint.Serve(context, Uri.UnescapeDataString(context.Request.Path.Value.TrimStart('/')))));

            // Derlenmiş ön yüzler: / ziyaretçi sitesi, /panel site yönetimi, /yonetim genel yönetim
            app.UseDefaultFiles();
            app.UseStaticFiles();
            app.Run(SpaFallback);
        }

        // Okuma uç noktaları herkese açıktır; veri değiştiren her istek geçerli bir token ister.
        private static async System.Threading.Tasks.Task RequireTokenForWrites(HttpContext context, Func<System.Threading.Tasks.Task> next)
        {
            var request = context.Request;
            bool isRead = HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method) || HttpMethods.IsOptions(request.Method);
            bool isOpen = request.Path.Equals("/login", StringComparison.OrdinalIgnoreCase)
                          || request.Path.StartsWithSegments("/demo");

            if (!isRead && !isOpen && context.User?.Identity?.IsAuthenticated != true)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(MessageCatalog.Translate(Messages.LoginRequired, LocalizeMessagesFilter.LanguageOf(request)));
                return;
            }
            await next();
        }

        // Tek sayfa uygulamaları kendi yönlendirmesini yapar: dosya bulunamayan adresler ilgili index.html'e düşer.
        private System.Threading.Tasks.Task SpaFallback(HttpContext context)
        {
            var path = context.Request.Path;
            string folder = path.StartsWithSegments("/panel") ? "panel"
                : path.StartsWithSegments("/yonetim") ? "yonetim"
                : "";
            var index = Path.Combine(Environment.WebRootPath ?? Path.Combine(Environment.ContentRootPath, "wwwroot"), folder, "index.html");

            if (!HttpMethods.IsGet(context.Request.Method) || Path.HasExtension(path.Value) || !File.Exists(index))
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                return System.Threading.Tasks.Task.CompletedTask;
            }
            context.Response.ContentType = "text/html; charset=utf-8";
            context.Response.Headers["Cache-Control"] = "no-cache";
            return context.Response.SendFileAsync(index);
        }
    }
}
