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

namespace XuanDaoNguyen.Tests
{
    [TestFixture]
    [Category("Account Tests")]
    public class GetUserTests : BaseTest
    {
        LoginModel login = JsonDataReader.Read<LoginModel>("TestData/LoginData.json");
        UserModel user = JsonDataReader.Read<UserModel>("TestData/UserData.json");
        UserBookModel book = JsonDataReader.Read<UserBookModel>("TestData/AddBookForGetUserData.json");


        [SetUp]
        public void Setup()
        {
            _userServices = new UserServices(_apiClient);
            _bookServices = new BookServices(_apiClient);

        }

        [Test]
        [Description("Verify user details are returned successfully with a valid token")]
        public void GetUserByIdSuccessfully()
        {
            LoginRequest loginRequest = new LoginRequest
            {
                userName = login.userName,
                password = login.password
            };
            var loginResponse = _userServices.Login(loginRequest.userName, loginRequest.password);
            var tokenResponse = JsonConvert.DeserializeObject<GenerateTokenResponse>(loginResponse.Content);
            var response = _userServices.GetUserById(user.userId, tokenResponse.token);
            UserResponse actualUser = response.As<UserResponse>();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Expected status code 200 OK");
            Assert.That(actualUser.userId, Is.EqualTo(user.userId), "Expected user ID to match the requested user ID");
            Assert.That(actualUser.username, Is.EqualTo(user.username), "Expected username to match the requested user");
            Assert.That(actualUser.Books, Is.Not.Null);
            if (actualUser.Books.Any())
            {
                foreach (var book in actualUser.Books)
                {
                    Assert.That(book.isbn, Is.Not.Null.And.Not.Empty);
                    Assert.That(book.title, Is.Not.Null.And.Not.Empty);
                }
            }
        }


        [Test]
        [Description("Verify user details include the expected book when the user has books in the collection")]
        public void GetUserByIdSuccessfullyWhenHasBooks()
        {
            LoginRequest loginRequest = new LoginRequest
            {
                userName = login.userName,
                password = login.password
            };

            var loginResponse = _userServices.Login(loginRequest.userName, loginRequest.password);
            var tokenResponse = JsonConvert.DeserializeObject<GenerateTokenResponse>(loginResponse.Content);

            var expectedIsbn = book.collectionOfIsbns[0].isbn;
            var userResponse = _userServices.GetUserById(user.userId, tokenResponse.token);
            var currentUser = userResponse.As<UserResponse>();
            if (!currentUser.Books.Any(x => x.isbn == expectedIsbn))
            {
                _bookServices.AddBookToCollection(user.userId, expectedIsbn, tokenResponse.token);
            }
            var response = _userServices.GetUserById(user.userId, tokenResponse.token);
            UserResponse actualUser = response.As<UserResponse>();

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Expected status code 200 OK");
            Assert.That(actualUser.userId, Is.EqualTo(user.userId), "Expected user ID to match the requested user ID");
            Assert.That(actualUser.username, Is.EqualTo(user.username), "Expected username to match the requested user");
            Assert.That(actualUser.Books.Any(x => x.isbn == expectedIsbn), Is.True, "Expected user to contain the added book");
        }


        [Test]
        [Description("Verify Get User returns 401 Unauthorized when an invalid token is provided")]
        public void GetUserByIdUnauthorized()
        {
            LoginRequest loginRequest = new LoginRequest
            {
                userName = login.userName,
                password = login.password
            };
            var loginResponse = _userServices.Login(loginRequest.userName, loginRequest.password);
            var response = _userServices.GetUserById(user.userId, "invalid token");
            ErrorResponse errorResponse = response.As<ErrorResponse>();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(errorResponse.code, Is.EqualTo(1200));
            Assert.That(errorResponse.message, Is.EqualTo("User not authorized!"));
        }

    }
}