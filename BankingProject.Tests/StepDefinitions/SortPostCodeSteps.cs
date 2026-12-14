using BankingProject.Tests.Pages;
using FluentAssertions;
using OpenQA.Selenium;
using TechTalk.SpecFlow;

namespace BankingProject.Tests.StepDefinitions;

[Binding]
public sealed class SortPostCodeSteps
{
    private readonly LoginPage _loginPage;
    private ManagerPage? _managerPage;
    private CustomersPage? _customersPage;

    public SortPostCodeSteps(IWebDriver driver)
    {
        _loginPage = new LoginPage(driver);
    }

    private ManagerPage Manager => _managerPage
        ?? throw new InvalidOperationException("Log in as Bank Manager first.");

    private CustomersPage Customers => _customersPage
        ?? throw new InvalidOperationException("Open the Customers tab first.");

    // ---------- Given ----------

    [Given(@"I open the XYZ Bank login page")]
    public void GivenIOpenTheLoginPage()
    {
        _loginPage.Open();
        _loginPage.IsOpened().Should().BeTrue("the login page must show both login buttons");
    }

    [Given(@"I log in as Bank Manager")]
    public void GivenILogInAsBankManager()
    {
        _managerPage = _loginPage.LoginAsBankManager();
    }

    [Given(@"I open the Customers tab")]
    public void GivenIOpenTheCustomersTab()
    {
        _customersPage = Manager.OpenCustomers();
    }

    [Given(@"I add a customer with First Name ""(.*)"", Last Name ""(.*)"" and Post Code ""(.*)""")]
    public void GivenIAddACustomer(string firstName, string lastName, string postCode)
    {
        var alertText = Manager.OpenAddCustomer().AddCustomer(firstName, lastName, postCode);
        alertText.Should().Contain("Customer added successfully");
    }

    // ---------- When ----------

    [When(@"I click the ""(.*)"" column header")]
    public void WhenIClickTheColumnHeader(string column)
    {
        Customers.ClickColumnHeader(column);
    }

    [When(@"I click the ""(.*)"" column header (\d+) times")]
    public void WhenIClickTheColumnHeaderNTimes(string column, int times)
    {
        for (var i = 0; i < times; i++)
        {
            Customers.ClickColumnHeader(column);
        }
    }

    // ---------- Then ----------

    [Then(@"the customers are sorted by Post Code in (ascending|descending) order")]
    public void ThenTheCustomersAreSortedByPostCode(string order)
    {
        var actual = Customers.GetPostCodes();
        actual.Should().HaveCountGreaterThan(1, "there must be several customers to check sorting");

        // AngularJS orderBy compares strings case-insensitively.
        var expected = order == "ascending"
            ? actual.OrderBy(p => p.ToLowerInvariant(), StringComparer.Ordinal).ToList()
            : actual.OrderByDescending(p => p.ToLowerInvariant(), StringComparer.Ordinal).ToList();

        actual.Should().Equal(expected, $"Post Codes must be sorted in {order} order");
    }

    [Then(@"the Post Code column shows the ""(up|down)"" sort indicator")]
    public void ThenThePostCodeColumnShowsIndicator(string direction)
    {
        Customers.GetSortIndicator("Post Code").Should().Be(direction);
    }

    [Then(@"the Post Codes are displayed in the following order:")]
    public void ThenThePostCodesAreDisplayedInOrder(Table table)
    {
        var expected = table.Rows.Select(r => r["Post Code"]).ToList();
        Customers.GetPostCodes().Should().Equal(expected);
    }

    [Then(@"the first customer in the list has Post Code ""(.*)""")]
    public void ThenTheFirstCustomerHasPostCode(string postCode)
    {
        Customers.GetPostCodes().First().Should().Be(postCode);
    }

    [Then(@"the last customer in the list has Post Code ""(.*)""")]
    public void ThenTheLastCustomerHasPostCode(string postCode)
    {
        Customers.GetPostCodes().Last().Should().Be(postCode);
    }
}
