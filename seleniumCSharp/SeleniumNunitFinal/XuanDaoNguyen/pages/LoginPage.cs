using OpenQA.Selenium;

public class LoginPage
{

    WebObject btnLogin = new WebObject("Login button", By.Id("login"));
    WebObject txtUserName = new WebObject("User name", By.Id("userName"));
    WebObject txtPassword = new WebObject("Password", By.Id("password"));

    public string UserNameResult()
    {
        return new WebObject("Username", By.Id("userName-value")).WaitForElementToBeVisible().Text.Trim();
    }

    public void GoToStore()
    {
        new WebObject("Add to your collection ", By.Id("gotoStore")).Click();
    }
    public void LoginSuccess(string username, string password)
    {
        btnLogin.Click();
        txtUserName.EnterText(username);
        txtPassword.EnterText(password);
        btnLogin.Click();
    }

    public bool BookIsInCollected(string title)
    {
        WebObject isCollected = new WebObject(
            $"Book title: {title}",
            By.XPath($"//div[@class='action-buttons']//a[text()='{title}']")
        );

        return isCollected.IsElementPresent();
    }

}