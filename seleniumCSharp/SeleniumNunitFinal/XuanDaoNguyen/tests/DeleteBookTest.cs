public class DeleteBookTest : BaseTest
{
    public static IEnumerable<TestCaseData> DeleteBookData()
    {
        foreach (LoginData loginModel in LoginDataSource.GetLoginData())
        {
            yield return new TestCaseData(
            new DeleteBookData
            {
                Title = "Git Pocket Guide",
                Login = loginModel
            }
        );
        }
    }

    [Test]
    [TestCaseSource(nameof(DeleteBookData))]
    public void DeleteBookSuccess(DeleteBookData data)
    {
        LoginPage loginPage = new LoginPage();

        loginPage.LoginSuccess(data.Login.UserName, data.Login.Password);
        DeletePage deletePage = new DeletePage();
        DetailBookPage detailBookPage = new DetailBookPage();
        SearchPage searchPage = new SearchPage();
        

        if (loginPage.BookIsInCollected(data.Title))
        {
            deletePage.DeleteBook();
            Assert.That(deletePage.TitleConfirmDelete(), Is.EqualTo("Do you want to delete this book?"));
            deletePage.ConfirmDeleteBook();
            Assert.That(WebObjectExtension.AddBookPopup(), Is.EqualTo("Book deleted."));
            WebObjectExtension.AcceptPopup();
            Assert.That(deletePage.IsBookDeleted(data.Title), Is.True);
        }
        else
        {
            loginPage.GoToStore();
            searchPage.SearchReturnsMatchingBooks(data.Title);
            detailBookPage.BookTitle(data.Title);
            Assert.That(detailBookPage.TitleBookDetail(), Is.EqualTo(data.Title));
            detailBookPage.AddToCollection();
            Assert.That(WebObjectExtension.AddBookPopup(), Is.EqualTo("Book added to your collection."));
            WebObjectExtension.AcceptPopup();
            deletePage.DeleteBook();
            Assert.That(deletePage.TitleConfirmDelete(), Is.EqualTo("Do you want to delete this book?"));
            deletePage.ConfirmDeleteBook();
            Assert.That(WebObjectExtension.AddBookPopup(), Is.EqualTo("Book deleted."));
            WebObjectExtension.AcceptPopup();
            Assert.That(deletePage.IsBookDeleted(data.Title), Is.True);
        }



    }
}