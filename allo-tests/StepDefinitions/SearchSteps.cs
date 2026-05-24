using AlloTests.Support;
using NUnit.Framework;
using TechTalk.SpecFlow;

namespace AlloTests.StepDefinitions;

[Binding]
public class SearchSteps
{
    private readonly DriverContext _context;

    public SearchSteps(DriverContext context)
    {
        _context = context;
    }

    [Given(@"I am on the allo\.ua home page")]
    public void GivenOnMainPage()
    {
        // Browser is started in BeforeScenario and navigates to BaseUrl.
    }

    [When(@"I search for ""(.*)""")]
    public void WhenSearch(string query)
    {
        _context.MainPage.Search(query);
    }

    [When(@"I enter ""(.*)"" in the search field")]
    public void WhenTypeIntoSearchField(string query)
    {
        _context.MainPage.TypeIntoSearchField(query);
    }

    [When(@"I submit search with Enter key")]
    public void WhenSubmitSearchWithEnter()
    {
        _context.MainPage.SubmitSearchWithEnter();
    }

    [When(@"I wait for the search results page")]
    public void WhenWaitForResultsPage()
    {
        _context.SearchResultsPage.WaitForResultsPage();
    }

    [When(@"I clear the search field")]
    public void WhenClearSearchField()
    {
        _context.MainPage.ClickClearSearchButton();
    }

    [Then(@"at least one product is displayed")]
    public void ThenAtLeastOneProductIsDisplayed()
    {
        Assert.That(_context.SearchResultsPage.GetProductCount(), Is.GreaterThan(0));
    }

    [Then(@"the first product title contains ""(.*)""")]
    public void ThenFirstProductTitleContains(string expectedFragment)
    {
        Assert.That(
            _context.SearchResultsPage.GetFirstProductTitle(),
            Does.Contain(expectedFragment).IgnoreCase);
    }

    [Then(@"no products are displayed")]
    public void ThenNoProductsAreDisplayed()
    {
        Assert.That(_context.SearchResultsPage.GetProductCount(), Is.EqualTo(0));
    }

    [Then(@"the empty results message is shown")]
    public void ThenEmptyResultsMessageIsDisplayed()
    {
        Assert.That(_context.SearchResultsPage.IsEmptyResultsDisplayed(), Is.True);
    }

    [Then(@"the page title contains ""(.*)""")]
    public void ThenPageTitleContains(string expectedFragment)
    {
        Assert.That(
            _context.SearchResultsPage.GetPageTitle(),
            Does.Contain(expectedFragment));
    }

    [Then(@"the search field contains ""(.*)""")]
    public void ThenSearchFieldContains(string expectedText)
    {
        Assert.That(_context.MainPage.GetSearchFieldText(), Is.EqualTo(expectedText));
    }

    [Then(@"the search field is empty")]
    public void ThenSearchFieldIsEmpty()
    {
        Assert.That(_context.MainPage.GetSearchFieldText(), Is.Empty);
    }
}
