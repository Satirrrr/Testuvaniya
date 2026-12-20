using OpenQA.Selenium;

namespace SauceDemo.Specs.Pages;

public class LoginPage : BasePage
{
    private const string Url = "https://www.saucedemo.com/";

    private static readonly By UserNameInput = By.Id("user-name");
    private static readonly By PasswordInput = By.Id("password");
    private static readonly By LoginButton = By.Id("login-button");
    private static readonly By ErrorMessage = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver) : base(driver) { }

    public void Open() => Driver.Navigate().GoToUrl(Url);

    public void Login(string userName, string password)
    {
        WaitVisible(UserNameInput).SendKeys(userName);
        WaitVisible(PasswordInput).SendKeys(password);
        Click(LoginButton);
    }

    public string GetErrorMessage() => WaitVisible(ErrorMessage).Text;
}
