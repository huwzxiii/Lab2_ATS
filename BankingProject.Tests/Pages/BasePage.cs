using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace BankingProject.Tests.Pages;

/// <summary>
/// Common helpers shared by all Page Objects.
/// </summary>
public abstract class BasePage
{
    protected const string BaseUrl = "https://www.globalsqa.com/angularJs-protractor/BankingProject/";

    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    protected IWebElement WaitForVisible(By locator) =>
        Wait.Until(d =>
        {
            var element = d.FindElement(locator);
            return element.Displayed ? element : null;
        })!;

    protected IWebElement WaitForClickable(By locator) =>
        Wait.Until(d =>
        {
            var element = d.FindElement(locator);
            return element.Displayed && element.Enabled ? element : null;
        })!;

    protected void Click(By locator) => WaitForClickable(locator).Click();

    protected void Type(By locator, string text)
    {
        var element = WaitForVisible(locator);
        element.Clear();
        element.SendKeys(text);
    }
}
