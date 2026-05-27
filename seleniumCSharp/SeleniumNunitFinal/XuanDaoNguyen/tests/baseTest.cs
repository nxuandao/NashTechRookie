using OpenQA.Selenium;

public class BaseTest
{
    protected IWebDriver driver;
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        ConfigurationUtils.ReadConfiguration("configs/AppSettings.json");
        string reportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "testResults", "index.html");
        reportPath = Path.GetFullPath(reportPath);
        Directory.CreateDirectory(Path.GetDirectoryName(reportPath)!);
        ExtentReportHelper.InitializeReport(reportPath, Environment.MachineName, "QA", ConfigurationUtils.GetConfigurationValue("Browser"));
        ExtentReportHelper.CreateTest(GetType().Name);
    }
    [SetUp]
    public void SetUp()
    {
        ExtentReportHelper.CreateNode(TestContext.CurrentContext.Test.Name);
        BrowserFactory.InitializeBrowser(ConfigurationUtils.GetConfigurationValue("Browser"));
        driver = BrowserFactory.GetWebDriver();
        DriverUtils.MaximizeWindow();
        DriverUtils.NavigateToUrl(ConfigurationUtils.GetConfigurationValue("TestUrl"));

    }

    [TearDown]
    public void TearDown()
    {
        var status =
            TestContext.CurrentContext.Result.Outcome.Status;

        var stackTrace =
            string.IsNullOrEmpty(
                TestContext.CurrentContext.Result.StackTrace)
            ? ""
            : TestContext.CurrentContext.Result.StackTrace;

        ExtentReportHelper.CreateTestResult(
            status,
            stackTrace,
            TestContext.CurrentContext.Test.ClassName,
            TestContext.CurrentContext.Test.Name
        );
        driver.Dispose();
        BrowserFactory.QuitBrowser();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        ExtentReportHelper.Flush();
    }




}