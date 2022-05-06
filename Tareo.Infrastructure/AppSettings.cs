using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Infrastructure
{
    internal class AppSettings
    {
        private static AppSettings _appSettings;
        public string AppSettingValue { get; set; }
        public static string GetValue(string key)
        {
            _appSettings = GetCurrentSettings(key);
            return _appSettings.AppSettingValue;
        }
        public AppSettings(IConfiguration config, string key)
        {
            AppSettingValue = config.GetValue<string>(key);
        }
        public static AppSettings GetCurrentSettings(string key)
        {
            var builder = new ConfigurationBuilder()
                            .SetBasePath(Directory.GetCurrentDirectory())
                            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                            .AddEnvironmentVariables();
            IConfigurationRoot configuration = builder.Build();
            return new AppSettings(configuration.GetSection("AppSettings"), key);
        }
    }
}
