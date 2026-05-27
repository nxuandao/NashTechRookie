using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework.Interfaces;
public class ExtentReportHelper
{
    static AventStack.ExtentReports.ExtentReports ExtentManager;


    public static ExtentTest ExtentTest;
    public static ExtentTest Node;

    public static void InitializeReport(string reportPath, string hostName, string environment, string browser)
    {
        if (ExtentManager != null)
        {
            return;
        }
        ExtentSparkReporter htmlReporter = new ExtentSparkReporter(reportPath);
        ExtentManager = new AventStack.ExtentReports.ExtentReports();
        ExtentManager.AttachReporter(htmlReporter);
        ExtentManager.AddSystemInfo("Host Name", hostName);
        ExtentManager.AddSystemInfo("Environment", environment);
        ExtentManager.AddSystemInfo("Browser ", browser);
        Console.WriteLine("Initialize report");
        
    }

    public static void Flush()
    {
        Console.WriteLine("before flush");
        ExtentManager.Flush();
        Console.WriteLine("after flush");
    }


    public static void CreateNode(string name)
    {
        Node = ExtentTest.CreateNode(name);
        Console.WriteLine("create node");
    }

    private static Dictionary<string, ExtentTest> extentTests = new();

    public static void CreateTest(string name)
    {
        if (!extentTests.ContainsKey(name))
        {
            extentTests[name] =
                ExtentManager.CreateTest(name);
        }

        ExtentTest = extentTests[name];

        Console.WriteLine("Create test");
    }

    public static void CreateTestResult(TestStatus status, string stacktrace, string className, string testName)
    {
        Status logstatus;
        switch (status)
        {
            case TestStatus.Failed:
                logstatus = Status.Fail;
                Node.Fail("#Test Name: " + testName + "#Status: " + logstatus + stacktrace);
                break;
            case TestStatus.Inconclusive:
                logstatus = Status.Warning;
                Node.Log(logstatus, "#Test Name: " + testName + "#Status: " + logstatus);
                break;
            case TestStatus.Skipped:
                logstatus = Status.Fail;
                Node.Skip("#Test Name: " + testName + "#Status: " + logstatus);
                break;
            default:
                logstatus = Status.Pass;
                Node.Log(logstatus, "#Test Name: " + testName + " #Status: " + logstatus);
                break;
        }
    }
}