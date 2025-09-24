using Microsoft.AspNetCore.Owin;
using Owin;
using Microsoft.Owin;
using System;
using NLog;


[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            // Configure NLog
            try
            {
                // Configure your logging setup here
                LogManager.Configuration = new NLog.Config.LoggingConfiguration();
                // Add any necessary logging targets and rules
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error setting up logging: {ex.Message}");
            }
        }
    }

    public static class ConfigurationSetup
    {
        public static void ConfigureConfiguration()
        {
            // Configure application settings and configuration
            try
            {
                // Configuration setup code here
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error setting up configuration: {ex.Message}");
            }
        }
    }

    public static class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IAppBuilder app)
        {
            // Configure dependency injection
            try
            {
                // Dependency injection setup code here
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error setting up dependency injection: {ex.Message}");
            }
        }
    }

    public static class AuthenticationConfig
    {
        public static void ConfigureAuthentication(IAppBuilder app)
        {
            // Configure authentication
            try
            {
                // Authentication setup code here
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error setting up authentication: {ex.Message}");
            }
        }
    }

    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            LoggingSetup.ConfigureLogging();

            ConfigurationSetup.ConfigureConfiguration();

            DependencyInjectionSetup.ConfigureDependencyInjection(app);

            AuthenticationConfig.ConfigureAuthentication(app);
        }
    }
}
