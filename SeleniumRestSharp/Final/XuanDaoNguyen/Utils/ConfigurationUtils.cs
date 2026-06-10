using Microsoft.Extensions.Configuration;

namespace XuanDaoNguyen.Utils;
public class ConfigurationUtils
{
    public static IConfiguration ? configuration;

    public static IConfiguration ReadConfiguration( string path)
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile(path, optional: false, reloadOnChange: true);

        configuration = builder.Build();

        return configuration;
    }

    public static string GetConfigurationValue(string key, IConfiguration ? config = null)
    {
        var configurationToUse = config ?? configuration;

        if (configurationToUse == null)
        {
            throw new Exception("Configuration has not been initialized.");
        }

        var value = configurationToUse[key];

        if (!string.IsNullOrEmpty(value))
        {
            return value;
        }

        throw new Exception($"Key '{key}' not found in configuration.");
    }
}