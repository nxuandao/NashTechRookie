using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using WebDriverManager.Helpers;

public static class BrowserFactory
{
    private static ThreadLocal<IWebDriver> ThreadLocalWebDriver = new ThreadLocal<IWebDriver>();

    public static void InitializeBrowser(string browserName)
    {   
        if (ThreadLocalWebDriver.Value != null)
        {
            return;
        }

        switch (browserName.ToLower())
        {
            case "chrome":

                new DriverManager().SetUpDriver(
                    new ChromeConfig(),
                    VersionResolveStrategy.MatchingBrowser
                );

                ChromeOptions chromeOptions = new ChromeOptions();

                chromeOptions.AddArgument("--start-maximized");

                ThreadLocalWebDriver.Value =
                    new ChromeDriver(chromeOptions);

                break;

            case "firefox":

                new DriverManager().SetUpDriver(
                    new FirefoxConfig(),
                    VersionResolveStrategy.MatchingBrowser
                );

                ThreadLocalWebDriver.Value =
                    new FirefoxDriver();

                break;

            default:
                throw new Exception(
                    $"Browser '{browserName}' is not supported"
                );
        }
    }

    public static IWebDriver GetWebDriver()
    {
        return ThreadLocalWebDriver.Value;
    }

    public static void QuitBrowser()
    {
        if (ThreadLocalWebDriver.Value != null)
        {
            ThreadLocalWebDriver.Value.Quit();
            // ThreadLocalWebDriver.Value.Dispose();
            ThreadLocalWebDriver.Value = null;
        }

    }
}