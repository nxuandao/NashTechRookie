using OpenQA.Selenium;

public class DetailBookPage
{
    public void BookTitle(string title)
    {
        WebObject booktitles = new WebObject($"Book title: {title}",
            By.XPath($"// div[@class = 'action-buttons'] // a[text() = '{title}']"));
        booktitles.Click();
    }

    public string TitleBookDetail()
    {
        return new WebObject("Book title detail ", By.XPath("//div[@id = 'title-wrapper']//label[@id='userName-value']")).WaitForElementToBeVisible().Text.Trim();
    }

    

    public void AddToCollection()
    {
        new WebObject("Add to your collection", By.XPath("//div[@class='text-right fullButton'] //button[@id='addNewRecordButton']")).Click();
    }

    
    

}