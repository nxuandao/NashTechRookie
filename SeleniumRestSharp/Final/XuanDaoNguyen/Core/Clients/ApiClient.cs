using RestSharp;
using XuanDaoNguyen.Core.Configs;
using XuanDaoNguyen.Utils;
using XuanDaoNguyen.Report;
using System.Text.Json;
using XuanDaoNguyen.Core.Utils;

namespace XuanDaoNguyen.Core.Clients
{
    public class ApiClient
    {
        private RestClient _client;
        private AppConfig _config;
        public ApiClient()
        {
            _config = new AppConfig();
            var options = new RestClientOptions(_config.BaseUrl);
            _client = new RestClient(options);
        }

        public RestResponse Excute(RestRequest request)
        {
            var response = _client.Execute(request);

            ExtentReportHelper.LogInfo($"Method: {request.Method}");
            ExtentReportHelper.LogInfo($"Endpoint: {request.Resource}");
            ExtentReportHelper.LogInfo($"Status Code: {(int)response.StatusCode} - {response.StatusCode}");

            if (!string.IsNullOrEmpty(response.Content))
            {
                ExtentReportHelper.LogJson(
                    "Response Body",
                    JsonHelper.FormatJson(response.Content)
                );
            }

            return response;
        }

        
    }
}