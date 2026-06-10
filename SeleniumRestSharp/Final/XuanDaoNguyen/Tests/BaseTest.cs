// using NUnit.Framework;
// using XuanDaoNguyen.Core.Clients;
// using XuanDaoNguyen.Core.Configs;
// using XuanDaoNguyen.Services;
// using XuanDaoNguyen.Report;
// using XuanDaoNguyen.Utils;
// namespace XuanDaoNguyen.Tests
// {
//     [SetUpFixture]
//     public class BaseTest
//     {
//         protected ApiClient _apiClient;
//         protected UserServices _userServices;
//         protected BookServices _bookServices;
//         protected AppConfig _config;

//         [OneTimeSetUp]
//         public void GlobalSetup()
//         {
//             _apiClient = new ApiClient();
//             _userServices = new UserServices(_apiClient);
//             _config = new AppConfig();
//             TestContext.Progress.WriteLine("=== Test Suite Started ===");
//             string reportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "TestResults", "index.html");
//             reportPath = Path.GetFullPath(reportPath);
//             Directory.CreateDirectory(Path.GetDirectoryName(reportPath)!);
//             ExtentReportHelper.InitializeReport(reportPath, Environment.MachineName, "QA", ConfigurationUtils.GetConfigurationValue("Browser"));
//             ExtentReportHelper.CreateTest(GetType().Name);
//         }

//         [TearDown]
//         public void TearDown()
//         {
//             var status =
//                 TestContext.CurrentContext.Result.Outcome.Status;

//             var stackTrace =
//                 string.IsNullOrEmpty(
//                     TestContext.CurrentContext.Result.StackTrace)
//                 ? ""
//                 : TestContext.CurrentContext.Result.StackTrace;

//             ExtentReportHelper.CreateTestResult(
//                 status,
//                 stackTrace,
//                 TestContext.CurrentContext.Test.ClassName,
//                 TestContext.CurrentContext.Test.Name
//             );
//         }



//         [SetUp]
//         public void SetUp()
//         {
//             ExtentReportHelper.CreateNode(TestContext.CurrentContext.Test.Name);

//         }

//         [OneTimeTearDown]
//         public void GlobalTeardown()
//         {
//             TestContext.Progress.WriteLine("=== Test Suite Finished ===");
//             ExtentReportHelper.Flush();

//         }
//     }
// }

using NUnit.Framework;
using XuanDaoNguyen.Core.Clients;
using XuanDaoNguyen.Core.Configs;
using XuanDaoNguyen.Services;
using XuanDaoNguyen.Report;

namespace XuanDaoNguyen.Tests
{
    public abstract class BaseTest
    {
        protected ApiClient _apiClient;
        protected UserServices _userServices;
        protected BookServices _bookServices;
        protected AppConfig _config;

        [OneTimeSetUp]
        public void GlobalSetup()
        {
            _apiClient = new ApiClient();
            _userServices = new UserServices(_apiClient);
            _bookServices = new BookServices(_apiClient);
            _config = new AppConfig();

            string reportPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "..", "..", "..",
                "TestResults",
                "index.html");

            reportPath = Path.GetFullPath(reportPath);

            Directory.CreateDirectory(
                Path.GetDirectoryName(reportPath)!);

            ExtentReportHelper.InitializeReport(
                reportPath,
                Environment.MachineName,
                "QA",
                "API");

            ExtentReportHelper.CreateTest(GetType().Name);
        }

        [SetUp]
        public void SetUp()
        {
            ExtentReportHelper.CreateNode(
                TestContext.CurrentContext.Test.Name);
        }

        [TearDown]
        public void TearDown()
        {
            var status =
                TestContext.CurrentContext.Result.Outcome.Status;

            var stackTrace =
                TestContext.CurrentContext.Result.StackTrace ?? "";

            ExtentReportHelper.CreateTestResult(
                status,
                stackTrace,
                TestContext.CurrentContext.Test.ClassName,
                TestContext.CurrentContext.Test.Name);
        }

        [OneTimeTearDown]
        public void GlobalTeardown()
        {
            ExtentReportHelper.Flush();
        }
    }
}