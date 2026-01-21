using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace PracticaFinal.Helpers
{
    public class HelperConfiguration
    {
        public static IConfigurationRoot GetConfiguration()
        {
            ConfigurationBuilder builder = new ConfigurationBuilder();
            builder.SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json", false, true);
            IConfigurationRoot configuration = builder.Build();
            return configuration;
        }

        public HelperConfiguration() { }
    }
}
