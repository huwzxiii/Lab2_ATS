using BankingProject.Tests.Drivers;
using BoDi;
using OpenQA.Selenium;
using TechTalk.SpecFlow;

namespace BankingProject.Tests.Hooks;

/// <summary>
/// Starts a fresh browser before every scenario and closes it afterwards.
/// The driver is registered in SpecFlow's DI container so step classes and pages can receive it.
/// </summary>
[Binding]
public sealed class WebDriverHooks
{
    private readonly IObjectContainer _container;
    private readonly ScenarioContext _scenarioContext;

    public WebDriverHooks(IObjectContainer container, ScenarioContext scenarioContext)
    {
        _container = container;
        _scenarioContext = scenarioContext;
    }

    [BeforeScenario]
    public void StartBrowser()
    {
        var driver = DriverFactory.CreateChrome();
        _container.RegisterInstanceAs(driver);
    }

    [AfterScenario]
    public void StopBrowser()
    {
        var driver = _container.Resolve<IWebDriver>();

        if (_scenarioContext.TestError != null)
        {
            SaveScreenshot(driver);
        }

        driver.Quit();
    }

    private void SaveScreenshot(IWebDriver driver)
    {
        try
        {
            var dir = Path.Combine(AppContext.BaseDirectory, "Screenshots");
            Directory.CreateDirectory(dir);
            var name = string.Concat(_scenarioContext.ScenarioInfo.Title.Split(Path.GetInvalidFileNameChars()));
            var file = Path.Combine(dir, $"{name}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
            ((ITakesScreenshot)driver).GetScreenshot().SaveAsFile(file);
            Console.WriteLine($"Screenshot saved: {file}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not save screenshot: {ex.Message}");
        }
    }
}
