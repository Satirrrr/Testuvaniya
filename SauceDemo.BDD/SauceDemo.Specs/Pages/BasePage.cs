using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Specs.Pages;

/// <summary>Base class for all Page Objects: holds the driver and explicit-wait helpers.</summary>
public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    protected IWebElement WaitVisible(By locator) =>
        Wait.Until(d =>
        {
            var element = d.FindElement(locator);
            return element.Displayed ? element : null;
        })!;

    protected void Click(By locator) => WaitVisible(locator).Click();

    protected bool IsPresent(By locator) => Driver.FindElements(locator).Count > 0;

    /// <summary>Waits until the element disappears from the DOM; returns false on timeout.</summary>
    protected bool WaitUntilAbsent(By locator)
    {
        try
        {
            return Wait.Until(d => d.FindElements(locator).Count == 0);
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    /// <summary>"Sauce Labs Bike Light" -> "sauce-labs-bike-light" (used in button ids on the site).</summary>
    protected static string ToSlug(string productName) =>
        productName.Trim().ToLowerInvariant().Replace(' ', '-');
}
