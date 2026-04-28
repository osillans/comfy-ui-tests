using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;

namespace ComfyUITests
{
    public class ComfyTests
    {
        private IWebDriver? driver;
        private WebDriverWait? wait;

        [SetUp]
        public void Setup()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");

            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        }

        [TearDown]
        public void Teardown()
        {
            try { driver?.Quit(); }
            catch { }
            finally
            {
                driver?.Dispose();
                driver = null;
            }
        }

        // TC_001: Головна сторінка завантажується
        [Test]
        public void TC_001_HomepageLoads()
        {
            var page = new HomePage(driver!, wait!).Open();

            Assert.IsTrue(page.IsLoaded(),
                $"URL головної сторінки некоректний. Отримано: '{page.CurrentUrl}'");

            Assert.IsTrue(page.HasContent(),
                "Сторінка не завантажилась — відсутній HTML-тег.");
        }

        // TC_002: Сторінка категорії "Смартфони" завантажується
        [Test]
        public void TC_002_CategoryPageLoads()
        {
            var page = new CategoryPage(driver!, wait!).Open();

            Assert.IsTrue(page.IsLoaded(),
                $"URL категорії некоректний. Отримано: '{page.CurrentUrl}'");

            Assert.IsTrue(page.HasBody(),
                "Body сторінки категорії відсутній.");
        }

        // TC_003: Пошук товару через URL працює
        [Test]
        public void TC_003_SearchViaUrlWorks()
        {
            var page = new SearchPage(driver!, wait!, "Samsung").Open();

            Assert.IsTrue(page.IsLoaded(),
                $"URL пошуку некоректний. Отримано: '{page.CurrentUrl}'");

            Assert.IsTrue(page.HasBody(),
                "Body сторінки пошуку відсутній.");
        }

        // TC_004: Сторінка товару (iPhone 15) завантажується
        [Test]
        public void TC_004_ProductPageLoads()
        {
            var page = new ProductPage(driver!, wait!).Open();

            Assert.IsTrue(page.IsLoaded(),
                $"URL сторінки товару некоректний. Отримано: '{page.CurrentUrl}'");

            Assert.IsTrue(page.HasBody(),
                "Body сторінки товару відсутній.");
        }

        // TC_005: Сторінка кошика доступна
        [Test]
        public void TC_005_CartPageIsAccessible()
        {
            var page = new CartPage(driver!, wait!).Open();

            Assert.IsTrue(page.IsLoaded(),
                $"URL кошика некоректний. Отримано: '{page.CurrentUrl}'");

            Assert.IsTrue(page.HasNo404(),
                $"Сторінка кошика повернула 404. URL: '{page.CurrentUrl}'");

            Assert.IsTrue(page.HasBody(),
                "Body сторінки кошика відсутній.");
        }
    }
}
