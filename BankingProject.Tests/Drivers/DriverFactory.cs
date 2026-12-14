using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace BankingProject.Tests.Drivers;

/// <summary>
/// Creates a configured Chrome WebDriver.
/// Selenium Manager (built into Selenium 4) downloads the matching chromedriver automatically.
/// Set the environment variable HEADLESS=1 to run without a visible browser window.
/// </summary>
public static class DriverFactory
{
    public static IWebDriver CreateChrome()
    {
        var options = new ChromeOptions();
        options.AddArgument("--window-size=1400,1000");
        options.AddArgument("--disable-search-engine-choice-screen");
        options.AddArgument("--no-first-run");

        if (Environment.GetEnvironmentVariable("HEADLESS") == "1")
        {
            options.AddArgument("--headless=new");
        }

        var driver = new ChromeDriver(options);
        driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60);
        return driver;
    }
}
