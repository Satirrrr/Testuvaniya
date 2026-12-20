using BoDi;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TechTalk.SpecFlow;

namespace SauceDemo.Specs.Hooks;

[Binding]
public class WebDriverHooks
{
    private readonly IObjectContainer _container;
    private readonly ScenarioContext _scenarioContext;
    private IWebDriver? _driver;

    public WebDriverHooks(IObjectContainer container, ScenarioContext scenarioContext)
    {
        _container = container;
        _scenarioContext = scenarioContext;
    }

    [BeforeScenario]
    public void StartBrowser()
    {
        var options = new ChromeOptions();
        options.AddArgument("--window-size=1366,900");
        options.AddArgument("--disable-notifications");
        // Disable Chrome password-manager popups that can block clicks on saucedemo
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

        if (Environment.GetEnvironmentVariable("HEADLESS") == "1")
            options.AddArgument("--headless=new");

        // Selenium Manager
        _driver = new ChromeDriver(options);

        // Make the driver available to step definitions through constructor injection.
        _container.RegisterInstanceAs<IWebDriver>(_driver);
    }

    [AfterScenario]
    public void StopBrowser()
    {
        if (_driver == null) return;

        if (_scenarioContext.TestError != null)
        {
            try
            {
                var fileName = $"{DateTime.Now:yyyyMMdd_HHmmss}_{Sanitize(_scenarioContext.ScenarioInfo.Title)}.png";
                var path = Path.Combine(AppContext.BaseDirectory, fileName);
                ((ITakesScreenshot)_driver).GetScreenshot().SaveAsFile(path);
                NUnit.Framework.TestContext.AddTestAttachment(path);
            }
            catch { /* a screenshot problem must never hide the real failure */ }
        }

        _driver.Quit();
    }

    private static string Sanitize(string name) =>
        string.Concat(name.Select(c => char.IsLetterOrDigit(c) ? c : '_'));
}
