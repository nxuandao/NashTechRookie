using OpenQA.Selenium;

public class DriverUtils
{

    public static void MaximizeWindow()
    {
        BrowserFactory.GetWebDriver().Manage().Window.Maximize();
    }

    public static void NavigateToUrl(string url)
    {
        BrowserFactory.GetWebDriver().Navigate().GoToUrl(url);
    }
}
