
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using System.Data.Entity.SqlServer;
using System.Data.Entity;
using WebOptimizer;

namespace Bookstore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add configuration sources
            builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddEnvironmentVariables();

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Add database connection string
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                // Fallback to the connection string from web.config if not in appsettings.json
                connectionString = "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";
                // Add the connection string to the configuration
                builder.Services.AddSingleton<IConfiguration>(config =>
                {
                    var configBuilder = new ConfigurationBuilder()
                        .AddConfiguration(builder.Configuration)
                        .AddInMemoryCollection(new Dictionary<string, string>
                        {
                            { "ConnectionStrings:BookstoreDatabaseConnection", connectionString }
                        });
                    return configBuilder.Build();
                });
            }

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews();

            // Register areas
            builder.Services.AddMvc()
                .AddMvcOptions(options =>
                {
                    // This would be where FilterConfig.RegisterGlobalFilters would apply filters
                });

            // Add bundling services (alternative to BundleConfig.RegisterBundles)
            builder.Services.AddWebOptimizer(pipeline =>
            {
                // Configure your bundles here
                // Example: pipeline.AddJavaScriptBundle("/js/bundle.js", "js/**/*.js");
            });

            // Configure logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            // Configure EntityFramework
            if (builder.Configuration.GetSection("EntityFramework").Exists())
            {
                // EntityFramework 6 configuration
                System.Data.Entity.Database.DefaultConnectionFactory = new System.Data.Entity.Infrastructure.SqlConnectionFactory();
                System.Data.Entity.Database.SetInitializer<System.Data.Entity.DbContext>(null); // No database initializer
            }

            var app = builder.Build();

            // Configure the HTTP request pipeline (formerly Configure method)
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            // Register global exception handler (equivalent to Application_Error)
            app.UseExceptionHandler(errorApp =>
            {
                errorApp.Run(async context =>
                {
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
                    var exception = exceptionHandlerPathFeature?.Error;

                    logger.LogError(exception, "Unhandled exception");

                    await context.Response.WriteAsync("An error occurred. Please try again later.");
                });
            });

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            // Use WebOptimizer middleware (equivalent to BundleConfig)
            app.UseWebOptimizer();

            app.UseRouting();

            app.UseAuthorization();

            // Configure routes (equivalent to RouteConfig.RegisterRoutes)
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                endpoints.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
            });

            app.Run();
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }

        // Helper methods to access configuration values similar to Web.config AppSettings
        public static string GetAppSetting(string key, string defaultValue = null)
        {
            return Configuration?["AppSettings:" + key] ?? defaultValue;
        }

        public static string GetConnectionString(string name)
        {
            return Configuration?.GetConnectionString(name);
        }

        // Environment settings from Web.config
        public static string Environment => GetAppSetting("Environment", "Development");
        public static string AuthenticationService => GetAppSetting("Services/Authentication", "local");
        public static string DatabaseService => GetAppSetting("Services/Database", "local");
        public static string FileService => GetAppSetting("Services/FileService", "local");
        public static string ImageValidationService => GetAppSetting("Services/ImageValidationService", "local");
        public static string LoggingService => GetAppSetting("Services/LoggingService", "local");
    }
}
