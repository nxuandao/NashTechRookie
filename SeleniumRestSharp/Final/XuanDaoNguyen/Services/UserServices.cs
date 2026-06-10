using RestSharp;
using XuanDaoNguyen.Core.Clients;
using XuanDaoNguyen.Core.Configs;
using XuanDaoNguyen.Core.Extensions;

namespace XuanDaoNguyen.Services
{
    public class UserServices
    {
        private ApiClient _apiClient;
        private AppConfig _config;

        public UserServices(ApiClient apiClient)
        {
            _apiClient = apiClient;
            _config = new AppConfig();
        }

        public RestResponse Login(string username, string password)
        {
            var request = new RestRequest(_config.GenerateTokenEndpoint, Method.Post);
            request.AddHeader("Content-Type", "application/json");
            var body = new
            {
                userName = username,
                password = password
            };
            request.AddJsonBody(body);
            return _apiClient.Excute(request);
        }

        public RestResponse GetUserById(string userId, string token)
        {
            var request = new RestRequest($"{_config.UserEndpoint}/{userId}", Method.Get);
            request.AddHeader("Authorization", $"Bearer {token}");
            return _apiClient.Excute(request);
        }
    }
}