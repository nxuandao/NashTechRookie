using System.Collections;

public class SearchTest : BaseTest
{

    [Test, TestCaseSource(typeof(SearchDataSource), nameof(SearchDataSource.GetSearchData))]
    public void SearchSuccess(SearchData model)
    {
        SearchPage searchPage = new SearchPage();
        searchPage.SearchReturnsMatchingBooks(model.searchItem);
        List<string> books =searchPage.SearchResults().ToList();
        Assert.That(books.Count, Is.GreaterThan(0));
        Assert.That(books.All(x =>x.ToLower().Contains(model.searchItem.ToLower())),Is.True);
    }


}