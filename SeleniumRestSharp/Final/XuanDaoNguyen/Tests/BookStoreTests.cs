using System.Net;
using FluentAssertions;
using Newtonsoft.Json;
using NUnit.Framework;
using XuanDaoNguyen.Core;
using XuanDaoNguyen.Services;
using XuanDaoNguyen.Models.Entities.LoginModel;
using XuanDaoNguyen.Models.Entities.UserModel;
using XuanDaoNguyen.Models.Responses;
using XuanDaoNguyen.Core.Extensions;
using XuanDaoNguyen.Models.Requests;
using XuanDaoNguyen.Utils;
using System.Runtime.CompilerServices;
using System.Reflection;


namespace XuanDaoNguyen.Tests
{
    [TestFixture]
    [Category("Book Tests")]
    public class BookStoreTests : BaseTest
    {
        LoginModel login = JsonDataReader.Read<LoginModel>("TestData/LoginData.json");
        UserModel user = JsonDataReader.Read<UserModel>("TestData/UserData.json");
        UserBookModel book = JsonDataReader.Read<UserBookModel>("TestData/AddBookData.json");
        ReplaceBookRequest replaceBookRequest = JsonDataReader.Read<ReplaceBookRequest>("TestData/ReplaceBookData.json");


        [SetUp]
        public void Setup()
        {
            _bookServices = new BookServices(_apiClient);
            _userServices = new UserServices(_apiClient);

        }

        [Test]
        [Description("Verify a book can be added successfully to the user's collection")]
        public void AddBookToCollectionSuccessfully()
        {
            LoginRequest loginRequest = new LoginRequest
            {
                userName = login.userName,
                password = login.password
            };
            var loginResponse = _userServices.Login(loginRequest.userName, loginRequest.password);
            var tokenResponse = JsonConvert.DeserializeObject<GenerateTokenResponse>(loginResponse.Content);
            var response = _bookServices.AddBookToCollection(user.userId, book.collectionOfIsbns[0].isbn, tokenResponse.token);
            var userResponse = _userServices.GetUserById(user.userId, tokenResponse.token);
            UserResponse actualUser = userResponse.As<UserResponse>();
            var addedBook = actualUser.Books.FirstOrDefault(x => x.isbn == book.collectionOfIsbns[0].isbn);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created), "Expected status code 201 Created");
            Assert.That(addedBook, Is.Not.Null);
            Assert.That(addedBook!.isbn, Is.EqualTo(book.collectionOfIsbns[0].isbn));
        }

        [Test]
        [Description("Verify Add Book returns 401 Unauthorized when an invalid token is provided")]
        public void AddBookToCollectionUnauthorized()
        {
            LoginRequest loginRequest = new LoginRequest
            {
                userName = login.userName,
                password = login.password
            };
            var loginResponse = _userServices.Login(loginRequest.userName, loginRequest.password);

            var response = _bookServices.AddBookToCollection(user.userId, book.collectionOfIsbns[0].isbn, "invalidToken");
            ErrorResponse errorResponse = response.As<ErrorResponse>();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(errorResponse.code, Is.EqualTo(1200));
            Assert.That(errorResponse.message, Is.EqualTo("User not authorized!"));
        }

        [Test]
        [Description("Verify a book can be removed successfully from the user's collection")]
        public void DeleteBookFromCollectionSuccessfully()
        {
            LoginRequest loginRequest = new LoginRequest
            {
                userName = login.userName,
                password = login.password
            };
            var loginResponse = _userServices.Login(loginRequest.userName, loginRequest.password);
            var tokenResponse = JsonConvert.DeserializeObject<GenerateTokenResponse>(loginResponse.Content);
            var response = _bookServices.DeleteBookFromCollection(book.collectionOfIsbns[0].isbn, user.userId, tokenResponse.token);
            var userResponse = _userServices.GetUserById(user.userId, tokenResponse.token);
            UserResponse actualUser = userResponse.As<UserResponse>();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent), "Expected status code 204 No Content");
            Assert.That(actualUser.Books.Any(x => x.isbn == book.collectionOfIsbns[0].isbn), Is.False, "Expected the user's book collection to not include the deleted book");

        }

        [Test]
        [Description("Verify Delete Book returns 401 Unauthorized when an invalid token is provided")]
        public void DeleteBookToCollectionUnauthorized()
        {
            LoginRequest loginRequest = new LoginRequest
            {
                userName = login.userName,
                password = login.password
            };
            var loginResponse = _userServices.Login(loginRequest.userName, loginRequest.password);
            var response = _bookServices.DeleteBookFromCollection(book.collectionOfIsbns[0].isbn, user.userId, "invalid token");
            ErrorResponse errorResponse = response.As<ErrorResponse>();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(errorResponse.code, Is.EqualTo(1200));
            Assert.That(errorResponse.message, Is.EqualTo("User not authorized!"));
        }

        [Test]
        [Description("Verify a book can be replaced successfully in the user's collection and the response matches the expected schema")]
        public void ReplaceBookInCollectionSuccessfully()
        {
            LoginRequest loginRequest = new LoginRequest
            {
                userName = login.userName,
                password = login.password
            };
            var loginResponse = _userServices.Login(loginRequest.userName, loginRequest.password);
            var tokenResponse = JsonConvert.DeserializeObject<GenerateTokenResponse>(loginResponse.Content);
            var checkUserBook = _userServices.GetUserById(user.userId, tokenResponse.token);

            UserResponse checkbook = checkUserBook.As<UserResponse>();

            if (checkbook.Books.Any(x => x.isbn == replaceBookRequest.isbn))
            {
                _bookServices.DeleteBookFromCollection(replaceBookRequest.isbn, user.userId, tokenResponse.token);
            }

            var isbnNeedReplace = book.collectionOfIsbns[0].isbn;
            if (!checkbook.Books.Any(x => x.isbn == isbnNeedReplace))
            {
                _bookServices.AddBookToCollection(user.userId, book.collectionOfIsbns[0].isbn, tokenResponse.token);
            }

            var response = _bookServices.ReplaceBookInCollection(replaceBookRequest.userId, isbnNeedReplace, replaceBookRequest.isbn, tokenResponse.token);
            var userResponse = _userServices.GetUserById(user.userId, tokenResponse.token);
            var isValid = SchemaValidator.Validate(response.Content!, "Schemas/UserResponseSchema.json");
            UserResponse actualUser = userResponse.As<UserResponse>();
            Assert.That(isValid, Is.True, "Response body does not match schema");
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Expected status code 200 OK");
            Assert.That(actualUser.Books.Any(x => x.isbn == replaceBookRequest.isbn), Is.True, "Expected new ISBN to be added");

        }

        [Test]
        [Description("Verify Replace Book returns 401 Unauthorized when an invalid token is provided")]
        public void ReplaceBookToCollectionUnauthorized()
        {
            LoginRequest loginRequest = new LoginRequest
            {
                userName = login.userName,
                password = login.password
            };

            var loginResponse = _userServices.Login(loginRequest.userName, loginRequest.password);
            var isbnNeedReplace = book.collectionOfIsbns[0].isbn;
            var response = _bookServices.ReplaceBookInCollection(replaceBookRequest.userId, isbnNeedReplace, replaceBookRequest.isbn, "invalid Token");
            ErrorResponse errorResponse = response.As<ErrorResponse>();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(errorResponse.code, Is.EqualTo(1200));
            Assert.That(errorResponse.message, Is.EqualTo("User not authorized!"));
        }
    }
}