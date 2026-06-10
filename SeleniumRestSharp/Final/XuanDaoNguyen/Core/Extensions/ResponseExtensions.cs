using Newtonsoft.Json;
using RestSharp;

namespace XuanDaoNguyen.Core.Extensions
{
    public static class ResponseExtensions
    {
        public static T? As<T>(this RestResponse response)
        {
            return JsonConvert.DeserializeObject<T>(response.Content!);
        }
    }
}