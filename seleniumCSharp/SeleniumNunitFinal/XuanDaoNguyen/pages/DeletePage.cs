using OpenQA.Selenium;

public class DeletePage
{

    WebObject btnProfile = new WebObject("Profile Page", By.CssSelector("a[href = '/profile']"));
    WebObject btnDeleteIcon = new WebObject("Delete Icon", By.XPath("//span[@title='Delete']"));

    public string TitleConfirmDelete()
    {
        return new WebObject("Confirm Delete ", By.ClassName("modal-body")).WaitForElementToBeVisible().Text.Trim();
    }
    public void DeleteBook()
    {
        btnProfile.Click();
        btnDeleteIcon.Click();

    }

    // public void DeleteBook(string title)
    // {
    //     if (IsBookInCollection(title))
    //     {
    //         btnProfile.Click();
    //         WebObject deleteIcon = new WebObject($"Delete Icon for book: {title}",
    //         By.XPath($"//tbody//td//a[text()='{title}']/following-sibling::span[@title='Delete']"));
    //         deleteIcon.Click();
    //     }
    //     else
    //     {
    //         btnProfile.Click();
    //         btnDeleteIcon.Click();
    //     }

    // }




    public void ConfirmDeleteBook()
    {
        new WebObject("Button Ok", By.Id("closeSmallModal-ok")).Click();
    }

    public bool IsBookDeleted(string title)
    {
        WebObject deletedBook = new WebObject($"Book title: {title}",
        By.XPath($"//tbody//td//a[text()='{title}']"));
        return deletedBook.GetElements().Count == 0;
    }

    public bool IsBookInCollection(string title)
    {
        WebObject bookInCollection = new WebObject($"Book title: {title}",
        By.XPath($"//tbody//td//a[text()='{title}']"));
        return bookInCollection.GetElements().Count > 0;
    }
}