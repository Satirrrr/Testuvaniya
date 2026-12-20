using NUnit.Framework;
using OpenQA.Selenium;
using SauceDemo.Specs.Pages;
using TechTalk.SpecFlow;

namespace SauceDemo.Specs.StepDefinitions;

[Binding]
public class RemoveFromCartSteps
{
    private readonly LoginPage _loginPage;
    private readonly InventoryPage _inventoryPage;
    private readonly CartPage _cartPage;

    public RemoveFromCartSteps(IWebDriver driver)
    {
        _loginPage = new LoginPage(driver);
        _inventoryPage = new InventoryPage(driver);
        _cartPage = new CartPage(driver);
    }

    // ---------- Background / Given ----------

    [Given(@"the user opens the Sauce Demo login page")]
    public void GivenTheUserOpensTheLoginPage() => _loginPage.Open();

    [Given(@"the user logs in as ""(.*)"" with password ""(.*)""")]
    public void GivenTheUserLogsInAs(string userName, string password)
    {
        _loginPage.Login(userName, password);
        Assert.That(_inventoryPage.IsOpened(), Is.True, "Products page was not opened after login");
    }

    [Given(@"the user adds ""(.*)"" to the cart")]
    public void GivenTheUserAddsToTheCart(string product) => _inventoryPage.AddToCart(product);

    [Given(@"the user opens the cart")]
    public void GivenTheUserOpensTheCart()
    {
        _inventoryPage.OpenCart();
        Assert.That(_cartPage.IsOpened(), Is.True, "Cart page was not opened");
    }

    // ---------- When ----------

    [When(@"the user removes ""(.*)"" on the cart page")]
    public void WhenTheUserRemovesOnTheCartPage(string product) => _cartPage.RemoveItem(product);

    [When(@"the user removes ""(.*)"" on the products page")]
    public void WhenTheUserRemovesOnTheProductsPage(string product)
    {
        Assert.That(_inventoryPage.IsRemoveButtonDisplayed(product), Is.True,
            $"The 'Remove' button for '{product}' did not appear after adding it to the cart (known problem_user defect)");
        _inventoryPage.RemoveFromCart(product);
    }

    // ---------- Then ----------

    [Then(@"the cart page should not contain ""(.*)""")]
    public void ThenTheCartPageShouldNotContain(string product) =>
        Assert.That(_cartPage.IsItemAbsent(product), Is.True, $"'{product}' is still in the cart");

    [Then(@"the cart page should contain ""(.*)""")]
    public void ThenTheCartPageShouldContain(string product) =>
        Assert.That(_cartPage.GetItemNames(), Does.Contain(product));

    [Then(@"the cart badge should not be displayed")]
    public void ThenTheCartBadgeShouldNotBeDisplayed() =>
        Assert.That(_cartPage.IsCartBadgeAbsent(), Is.True,
            "Cart badge is still displayed - the product was not removed");

    [Then(@"the cart badge should show (\d+)")]
    public void ThenTheCartBadgeShouldShow(int expected) =>
        Assert.That(_cartPage.GetCartBadgeCount(), Is.EqualTo(expected));
}
