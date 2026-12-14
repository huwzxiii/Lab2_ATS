using OpenQA.Selenium;

namespace BankingProject.Tests.Pages;

/// <summary>
/// Bank Manager area with three tabs: Add Customer, Open Account, Customers.
/// </summary>
public class ManagerPage : BasePage
{
    private static readonly By AddCustomerTab = By.CssSelector("button[ng-click='addCust()']");
    private static readonly By OpenAccountTab = By.CssSelector("button[ng-click='openAccount()']");
    private static readonly By CustomersTab = By.CssSelector("button[ng-click='showCust()']");

    public ManagerPage(IWebDriver driver) : base(driver) { }

    public ManagerPage WaitUntilLoaded()
    {
        WaitForVisible(CustomersTab);
        WaitForVisible(AddCustomerTab);
        WaitForVisible(OpenAccountTab);
        return this;
    }

    public CustomersPage OpenCustomers()
    {
        Click(CustomersTab);
        return new CustomersPage(Driver).WaitUntilLoaded();
    }

    public AddCustomerPage OpenAddCustomer()
    {
        Click(AddCustomerTab);
        return new AddCustomerPage(Driver).WaitUntilLoaded();
    }
}
