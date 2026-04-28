using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace ComfyUITests
{
    public abstract class BasePage
    {
        protected readonly IWebDriver Driver;
        protected readonly WebDriverWait Wait;

        protected BasePage(IWebDriver driver, WebDriverWait wait)
        {
            Driver = driver;
            Wait = wait;
        }

        protected void WaitForPageLoad()
        {
            Wait.Until(d =>
            {
                object? state = ((IJavaScriptExecutor)d)
                    .ExecuteScript("return document.readyState");
                return "complete".Equals(state?.ToString());
            });
        }

        public string CurrentUrl => Driver.Url;
    }

    public class HomePage : BasePage
    {
        public const string PageUrl = "https://comfy.ua/ua/";

        public HomePage(IWebDriver driver, WebDriverWait wait) : base(driver, wait) { }

        public HomePage Open()
        {
            Driver.Navigate().GoToUrl(PageUrl);
            WaitForPageLoad();
            return this;
        }

        public bool IsLoaded() => Driver.Url.StartsWith(PageUrl);
        public bool HasContent() => Driver.FindElements(By.TagName("html")).Count > 0;
    }

    public class CategoryPage : BasePage
    {
        public const string PageUrl = "https://comfy.ua/ua/smartfon/";

        public CategoryPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait) { }

        public CategoryPage Open()
        {
            Driver.Navigate().GoToUrl(PageUrl);
            WaitForPageLoad();
            return this;
        }

        public bool IsLoaded() =>
            Driver.Url.Contains("/smartfon/", StringComparison.OrdinalIgnoreCase);

        public bool HasBody() => Driver.FindElements(By.TagName("body")).Count > 0;
    }

    public class SearchPage : BasePage
    {
        private readonly string _query;

        public static string BuildUrl(string query) =>
            $"https://comfy.ua/ua/search/?q={Uri.EscapeDataString(query)}";

        public SearchPage(IWebDriver driver, WebDriverWait wait, string query)
            : base(driver, wait)
        {
            _query = query;
        }

        public SearchPage Open()
        {
            Driver.Navigate().GoToUrl(BuildUrl(_query));
            WaitForPageLoad();
            return this;
        }

        public bool IsLoaded() =>
            Driver.Url.Contains("search", StringComparison.OrdinalIgnoreCase) ||
            Driver.Url.Contains("q=", StringComparison.OrdinalIgnoreCase) ||
            Driver.Url.Contains(_query, StringComparison.OrdinalIgnoreCase);

        public bool HasBody() => Driver.FindElements(By.TagName("body")).Count > 0;
    }

    public class ProductPage : BasePage
    {
        public const string PageUrl =
            "https://comfy.ua/ua/smartfon-apple-iphone-15-128gb-black.html";

        public ProductPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait) { }

        public ProductPage Open()
        {
            Driver.Navigate().GoToUrl(PageUrl);
            WaitForPageLoad();
            return this;
        }

        public bool IsLoaded() =>
            Driver.Url.Contains("iphone", StringComparison.OrdinalIgnoreCase) ||
            Driver.Url.Contains("smartfon", StringComparison.OrdinalIgnoreCase);

        public bool HasBody() => Driver.FindElements(By.TagName("body")).Count > 0;
    }

    public class CartPage : BasePage
    {
        public const string PageUrl = "https://comfy.ua/ua/checkout/cart/";

        public CartPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait) { }

        public CartPage Open()
        {
            Driver.Navigate().GoToUrl(PageUrl);
            WaitForPageLoad();
            return this;
        }

        public bool IsLoaded() =>
            Driver.Url.Contains("cart", StringComparison.OrdinalIgnoreCase) ||
            Driver.Url.Contains("checkout", StringComparison.OrdinalIgnoreCase) ||
            Driver.Url.Contains("comfy.ua", StringComparison.OrdinalIgnoreCase);

        public bool HasNo404() => !Driver.Url.Contains("404");
        public bool HasBody() => Driver.FindElements(By.TagName("body")).Count > 0;
    }
}
