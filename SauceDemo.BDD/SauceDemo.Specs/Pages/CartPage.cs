using OpenQA.Selenium;

namespace SauceDemo.Specs.Pages;

/// <summary>"Your Cart" page (/cart.html). The cart badge lives in the shared header, so it is checked here.</summary>
public class CartPage : BasePage
{
    private static readonly By Title = By.CssSelector("[data-test='title']");
    private static readonly By ItemNames = By.CssSelector("[data-test='inventory-item-name']");
    private static readonly By CartBadge = By.CssSelector("[data-test='shopping-cart-badge']");

    public CartPage(IWebDriver driver) : base(driver) { }

    private static By RemoveButton(string product) => By.Id($"remove-{ToSlug(product)}");

    /// <summary>
    /// Waits for the real navigation to /cart.html. The "title" locator also exists on the
    /// Products page, so checking only the text right after the click is a race condition.
    /// </summary>
    public bool IsOpened()
    {
        try { return Wait.Until(d => d.Url.Contains("/cart.html") && d.FindElement(Title).Text == "Your Cart"); }
        catch (WebDriverTimeoutException) { return false; }
    }

    public void RemoveItem(string product) => Click(RemoveButton(product));

    public IReadOnlyList<string> GetItemNames() =>
        Driver.FindElements(ItemNames).Select(e => e.Text).ToList();

    public bool IsItemAbsent(string product)
    {
        try { return Wait.Until(_ => !GetItemNames().Contains(product)); }
        catch (WebDriverTimeoutException) { return false; }
    }

    public bool IsCartBadgeAbsent() => WaitUntilAbsent(CartBadge);

    public int GetCartBadgeCount() => int.Parse(WaitVisible(CartBadge).Text);
}
