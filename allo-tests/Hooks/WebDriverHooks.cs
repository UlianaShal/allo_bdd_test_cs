using AlloTests.Pages;
using AlloTests.Support;
using TechTalk.SpecFlow;

namespace AlloTests.Hooks;

[Binding]
public class WebDriverHooks
{
    private readonly DriverContext _context;

    public WebDriverHooks(DriverContext context)
    {
        _context = context;
    }

    [BeforeScenario]
    public void StartBrowser()
    {
        _context.Driver = WebDriverFactory.Create();
        _context.MainPage = new MainPage(_context.Driver);
        _context.SearchResultsPage = new SearchResultsPage(_context.Driver);
    }

    [AfterScenario]
    public void StopBrowser()
    {
        _context.Driver?.Quit();
        _context.Driver?.Dispose();
    }
}
