using OpenQA.Selenium;

namespace SauceDemo.Specs.Pages;

/// <summary>"Products" page (/inventory.html).</summary>
public class InventoryPage : BasePage
{
    private static readonly By Title = By.CssSelector("[data-test='title']");
    private static readonly By CartLink = By.CssSelector("[data-test='shopping-cart-link']");

    public InventoryPage(IWebDriver driver) : base(driver) { }

    private static By AddButton(string product) => By.Id($"add-to-cart-{ToSlug(product)}");
    private static By RemoveButton(string product) => By.Id($"remove-{ToSlug(product)}");

    public bool IsOpened()
    {
        try { return Wait.Until(d => d.Url.Contains("/inventory.html") && d.FindElement(Title).Text == "Products"); }
        catch (WebDriverTimeoutException) { return false; }
    }

    /// <summary>True if the "Remove" button of the product is shown (it replaces "Add to cart" after adding).</summary>
    public bool IsRemoveButtonDisplayed(string product)
    {
        try { return Wait.Until(d => d.FindElement(RemoveButton(product)).Displayed); }
        catch (WebDriverTimeoutException) { return false; }
    }

    public void AddToCart(string product) => Click(AddButton(product));

    public void RemoveFromCart(string product) => Click(RemoveButton(product));

    public void OpenCart() => Click(CartLink);
}
