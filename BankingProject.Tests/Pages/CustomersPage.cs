using OpenQA.Selenium;

namespace BankingProject.Tests.Pages;

/// <summary>
/// "Customers" tab: table of customers with sortable First Name / Last Name / Post Code columns.
/// </summary>
public class CustomersPage : BasePage
{
    private static readonly By CustomersTable = By.CssSelector("table.table");
    private static readonly By CustomerRows = By.CssSelector("tbody tr[ng-repeat^='cust in Customers']");
    private static readonly By SearchInput = By.CssSelector("input[ng-model='searchCustomer']");

    private static readonly Dictionary<string, string> SortKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        ["First Name"] = "fName",
        ["Last Name"] = "lName",
        ["Post Code"] = "postCd",
    };

    // Column index (1-based) of the Post Code cell in a customer row.
    private const int PostCodeColumn = 3;

    public CustomersPage(IWebDriver driver) : base(driver) { }

    public CustomersPage WaitUntilLoaded()
    {
        WaitForVisible(CustomersTable);
        WaitForVisible(SearchInput);
        Wait.Until(d => d.FindElements(CustomerRows).Count > 0);
        return this;
    }

    public CustomersPage ClickColumnHeader(string columnName)
    {
        Click(HeaderLink(columnName));
        return this;
    }

    /// <summary>
    /// Direction of the caret shown next to the header: "up" (descending), "down" (ascending) or "none".
    /// The caret spans are empty icons, so visibility is read from AngularJS's ng-show ("ng-hide" class).
    /// </summary>
    public string GetSortIndicator(string columnName)
    {
        var header = WaitForVisible(HeaderLink(columnName));
        if (IsShown(header.FindElement(By.CssSelector("span.fa-caret-up")))) return "up";
        if (IsShown(header.FindElement(By.CssSelector("span.fa-caret-down")))) return "down";
        return "none";
    }

    private static bool IsShown(IWebElement element) =>
        !(element.GetAttribute("class") ?? string.Empty).Split(' ').Contains("ng-hide");

    public IReadOnlyList<string> GetPostCodes() => GetColumnValues(PostCodeColumn);

    private IReadOnlyList<string> GetColumnValues(int column) =>
        Driver.FindElements(CustomerRows)
            .Select(row => row.FindElement(By.CssSelector($"td:nth-child({column})")).Text.Trim())
            .ToList();

    private static By HeaderLink(string columnName)
    {
        if (!SortKeys.TryGetValue(columnName, out var key))
        {
            throw new ArgumentException($"Column '{columnName}' is not sortable.", nameof(columnName));
        }
        return By.CssSelector($"thead a[ng-click*=\"'{key}'\"]");
    }
}
