using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;


public static class WebObjectExtension
{
    private static WebDriverWait GetWait()
    {
        int timeout = int.Parse(ConfigurationUtils.GetConfigurationValue("WebDriverWait:Timeout"));
        return new WebDriverWait(BrowserFactory.GetWebDriver(), TimeSpan.FromSeconds(timeout));
    }

    public static IWebElement WaitForElementToBeVisible(this WebObject webObject)
    {
        var wait = GetWait();
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        return wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(webObject.By));
    }

    public static IWebElement WaitForElementToBeClickable(this WebObject webObject)
    {
        var wait = GetWait();
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        return wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(webObject.By));
    }

    public static bool IsElementDisplayed(this WebObject webObject)
    {
        var wait = GetWait();
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        return wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(webObject.By)).Displayed;
    }

    public static void WaitUntilUrlContains(string url)
    {
        var wait = GetWait();
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.UrlContains(url));
    }

    public static IAlert WaitForAlert()
    {
        var wait = GetWait();
        return wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.AlertIsPresent());
    }
    public static IList<string> GetTextsResult(
    this WebObject webObject)
    {
        var wait = GetWait();
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        wait.Until(driver => driver.FindElements(webObject.By).Count > 0);
        return BrowserFactory.GetWebDriver().FindElements(webObject.By).Select(x => x.Text.Trim()).ToList();
    }

    public static string GetText(this WebObject webObject)
    {
        var wait = GetWait();
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        return wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(webObject.By)).Text;
    }

    public static void EnterText(this WebObject webObject, string text)
    {
        var wait = GetWait();
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));

        IWebElement element = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(webObject.By));
        element.Clear();
        element.SendKeys(text);
    }

    public static void SendKey(this WebObject webObject, string text)
    {
        var wait = GetWait();
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        IWebElement element =
        wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(webObject.By));
        element.SendKeys(text);
    }

    public static void Click(this WebObject webObject)
    {
        var wait = GetWait();
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        IWebElement element = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(webObject.By));
        ((IJavaScriptExecutor)BrowserFactory.GetWebDriver()).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", element);
        try
        {
            element.Click();
        }
        catch (ElementClickInterceptedException)
        {
            ((IJavaScriptExecutor)BrowserFactory.GetWebDriver())
            .ExecuteScript("arguments[0].click();", element);
        }
    }

    public static void SelectDate(WebObject dateInput, string date)
    {
        DateTime dod = DateTime.Parse(date);
        string day = dod.Day.ToString();
        string month = dod.ToString("MMMM");
        string year = dod.Year.ToString();

        dateInput.Click();

        new SelectElement(BrowserFactory.GetWebDriver().FindElement(By.ClassName("react-datepicker__month-select"))).SelectByText(month);
        new SelectElement(BrowserFactory.GetWebDriver().FindElement(By.ClassName("react-datepicker__year-select"))).SelectByText(year);
        BrowserFactory.GetWebDriver().FindElement(By.XPath($"//div[text()='{day}' and not(contains(@class,'react-datepicker__day--outside-month'))]")).Click();

    }

    public static void UploadFile(WebObject webObject, string filePath)
    {
        var wait = GetWait();
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        IWebElement element = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(webObject.By));
        element.SendKeys(filePath);
    }

    public static void AcceptPopup()
    {
        WaitForAlert().Accept();
    }
    public static string AddBookPopup()
    {
        return WaitForAlert().Text.Trim();
    }

    public static IReadOnlyCollection<IWebElement> GetElements(this WebObject webObject)
    {
        return BrowserFactory.GetWebDriver().FindElements(webObject.By);
    }

    public static bool IsElementPresent(this WebObject webObject)
    {
        try
        {
            return webObject.WaitForElementToBeVisible().Displayed;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
        catch (NoSuchElementException)
        {
            return false;
        }
    }



}