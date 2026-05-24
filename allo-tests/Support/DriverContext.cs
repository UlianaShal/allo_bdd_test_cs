using AlloTests.Pages;
using OpenQA.Selenium;

namespace AlloTests.Support;

public class DriverContext
{
    public IWebDriver Driver { get; set; } = null!;
    public MainPage MainPage { get; set; } = null!;
    public SearchResultsPage SearchResultsPage { get; set; } = null!;
}
