using OpenQA.Selenium;

public class SearchPage
{

    WebObject txtSearch = new WebObject("Type to search", By.Id("searchBox"));
    WebObject btnIconSearch = new WebObject("Button Search", By.XPath("//input[@id = 'searchBox']/following-sibling::button"));
    WebObject searchResult = new WebObject("Search Result", By.XPath("//div[@class='action-buttons']/span/a[contains(text(),'Design')]"));

    public IList<string> SearchResults()
    {
        return searchResult.GetTextsResult();
    }


    public void SearchReturnsMatchingBooks(string bookname)
    {
        txtSearch.EnterText(bookname);
        btnIconSearch.Click();
    }






}