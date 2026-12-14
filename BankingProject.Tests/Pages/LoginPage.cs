using OpenQA.Selenium;

namespace BankingProject.Tests.Pages;

/// <summary>
/// Start page of XYZ Bank: "Customer Login" / "Bank Manager Login".
/// </summary>
public class LoginPage : BasePage
{
    private static readonly By BankManagerLoginButton = By.CssSelector("button[ng-click='manager()']");
    private static readonly By CustomerLoginButton = By.CssSelector("button[ng-click='customer()']");

    public LoginPage(IWebDriver driver) : base(driver) { }

    public LoginPage Open()
    {
        Driver.Navigate().GoToUrl(BaseUrl + "#/login");
        WaitForVisible(BankManagerLoginButton);
        return this;
    }

    public bool IsOpened() =>
        Driver.FindElements(BankManagerLoginButton).Count > 0 &&
        Driver.FindElements(CustomerLoginButton).Count > 0;

    public ManagerPage LoginAsBankManager()
    {
        Click(BankManagerLoginButton);
        return new ManagerPage(Driver).WaitUntilLoaded();
    }
}
