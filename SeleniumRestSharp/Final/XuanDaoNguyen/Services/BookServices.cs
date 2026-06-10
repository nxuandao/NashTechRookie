using RestSharp;
using XuanDaoNguyen.Core.Clients;
using XuanDaoNguyen.Core.Configs;
using XuanDaoNguyen.Core.Extensions;

namespace XuanDaoNguyen.Services
{
    public class BookServices
    {
        private ApiClient _apiClient;
        private AppConfig _config;

        public BookServices(ApiClient apiClient)
        {
            _apiClient = apiClient;
            _config = new AppConfig();
        }

        public RestResponse GetBookById(string bookId, string token)
        {
            var request = new RestRequest($"{_config.BooksEndpoint}/{bookId}", Method.Get);
            request.AddHeader("Authorization", $"Bearer {token}");
            
            return _apiClient.Excute(request);

        }

        public RestResponse AddBookToCollection(string userId, string isbn, string token)
        {
            var request = new RestRequest(_config.BooksEndpoint, Method.Post);
            request.AddHeader("Authorization", $"Bearer {token}");
            request.AddHeader("Content-Type", "application/json");
            var body = new
            {
                userId = userId,
                collectionOfIsbns = new[]
                {
                    new { Isbn = isbn }
                }
            };
            request.AddJsonBody(body);
            return _apiClient.Excute(request);
        }

        public RestResponse DeleteBookFromCollection(string isbn, string userId, string token)
        {
            var request = new RestRequest(_config.DeleteBookEndpoint, Method.Delete);
            request.AddHeader("Authorization", $"Bearer {token}");
            request.AddHeader("Content-Type", "application/json");
            var body = new
            {
                isbn = isbn,
                userId = userId
            };
            request.AddJsonBody(body);
            return _apiClient.Excute(request);
        }

        public RestResponse ReplaceBookInCollection(string UserId, string OldIsbn, string NewIsbn, string token)
        {
            var request = new RestRequest($"{_config.ReplaceBookEndpoint}/{OldIsbn}", Method.Put);
            request.AddHeader("Authorization", $"Bearer {token}");
            request.AddHeader("Content-Type", "application/json");
            var body = new
            {
                userId = UserId,
                isbn = NewIsbn
            };
            request.AddJsonBody(body);
            return _apiClient.Excute(request);
        }
    }
}