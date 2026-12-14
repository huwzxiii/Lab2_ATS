using OpenQA.Selenium;

namespace BankingProject.Tests.Pages;

/// <summary>
/// "Add Customer" form of the Bank Manager area.
/// </summary>
public class AddCustomerPage : BasePage
{
    private static readonly By FirstNameInput = By.CssSelector("input[ng-model='fName']");
    private static readonly By LastNameInput = By.CssSelector("input[ng-model='lName']");
    private static readonly By PostCodeInput = By.CssSelector("input[ng-model='postCd']");
    private static readonly By SubmitButton = By.CssSelector("form[name='myForm'] button[type='submit']");

    public AddCustomerPage(IWebDriver driver) : base(driver) { }

    public AddCustomerPage WaitUntilLoaded()
    {
        WaitForVisible(FirstNameInput);
        return this;
    }

    /// <summary>
    /// Fills the form, submits it and accepts the "Customer added successfully" alert.
    /// Returns the alert text.
    /// </summary>
    public string AddCustomer(string firstName, string lastName, string postCode)
    {
        Type(FirstNameInput, firstName);
        Type(LastNameInput, lastName);
        Type(PostCodeInput, postCode);
        Click(SubmitButton);

        var alert = Wait.Until<IAlert?>(d =>
        {
            try { return d.SwitchTo().Alert(); }
            catch (NoAlertPresentException) { return null; }
        })!;
        var text = alert.Text ?? string.Empty;
        alert.Accept();
        return text;
    }
}
