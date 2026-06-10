using Microsoft.Extensions.Configuration;
namespace XuanDaoNguyen.Core.Configs
{
    public class AppConfig
    {
        private IConfiguration _configuration;
        public AppConfig()
        {
            _configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile(@"Configuration\AppSetting.json", optional: false, reloadOnChange: true)
                .Build();
        }

        public string? BaseUrl => _configuration["BaseUrl"];
        public string? AccessToken => _configuration["AccessToken"];
        public string? UserEndpoint => _configuration["UserEndpoint"];
        public string? BooksEndpoint => _configuration["BooksEndpoint"];
        public string? DeleteBookEndpoint => _configuration["DeleteBookEndpoint"];
        public string? GenerateTokenEndpoint => _configuration["GenerateTokenEndpoint"];
        public string? ReplaceBookEndpoint => _configuration["ReplaceBookEndpoint"];
    }
}