using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NUnit.Framework.Legacy;
using OfficeOpenXml;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System.Linq;
using Assert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;
using System.Threading;
using NUnit.Framework;
using OpenQA.Selenium.Interactions;

namespace OrderThenCheckQuantity
{
    [TestClass]
    public class IntegratedOrder
    {
        private static IWebDriver driver;

        [ClassInitialize]
        public static void ClassInitialize(Microsoft.VisualStudio.TestTools.UnitTesting.TestContext context)
        {
            // Initialize the WebDriver once for all tests
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
        }

        [ClassCleanup]
        public static void ClassCleanup()
        {
            // Quit the WebDriver after all tests are done
            driver?.Quit();
        }
        [TestMethod]
        public void IntegrateOrderThenCheckQuantity()
        {
            // Open the website
            driver.Navigate().GoToUrl("https://localhost:44373/");
            // Assert home page is not null and click on login page redict button
            IWebElement loginButton = driver.FindElement(By.Name("loginButton"));
            Assert.IsNotNull(loginButton);
            loginButton.Click();
            // Assert login page is not null then type username and password then login as admin
            IWebElement loginPage = driver.FindElement(By.XPath("/html/body/div[1]/div/main/div/div/div/div/div[1]/h3"));
            Assert.AreEqual("Đăng nhập", loginPage.Text);
            driver.FindElement(By.Name("userMail")).SendKeys("Admin@gmail.com");
            driver.FindElement(By.Name("password")).SendKeys("123456");
            driver.FindElement(By.Name("login")).Click();
            // Assert the menu is not null then go to order management page
            IWebElement menuElement = driver.FindElement(By.XPath("/html/body/div[1]/div[1]/nav/div[1]/div/div[1]/h5"));
            string menuText = menuElement.Text.Trim();
            Assert.IsTrue(menuText == "MENU");

            IWebElement productLink = driver.FindElement(By.XPath("/html/body/div[1]/div[1]/nav/div[1]/div/div[2]/a"));
            Assert.IsNotNull(productLink);
            productLink.Click();
            Thread.Sleep(1000);
            //Assert the product management page is not null then assert the quantity of the product first
            IWebElement productManagementPage = driver.FindElement(By.XPath("/html/body/div[1]/div[2]/main/div/h2"));
            Assert.AreEqual("Sản phẩm", productManagementPage.Text);
            try
            {
                // Find all rows in the table
                var rows = driver.FindElements(By.TagName("tr"));

                foreach (var row in rows)
                {
                    // Find all <td> elements within the row
                    var columns = row.FindElements(By.TagName("td"));

                    // Ensure the row has enough columns to contain the quantity
                    if (columns.Count >= 5)
                    {
                        // Check if the first column contains "Cải ngọt"
                        if (columns[0].Text.Contains("Cải ngọt"))
                        {
                            // Get the quantity from the 5th column
                            string quantity = columns[4].Text.Trim();
                            Assert.AreEqual("10", quantity, "Số lượng không đúng!");
                            break; // Stop after finding the first match
                        }
                    }
                }
            }
            catch (NoSuchElementException)
            {
                Console.WriteLine("Không tìm thấy số lượng.");
            }
            driver.FindElement(By.Id("userDropdown")).Click();
            driver.FindElement(By.XPath("/html/body/nav/ul/li/div/a[2]")).Click();
            // Assert home page is not null and click on login page redict button
            Thread.Sleep(1000);
            IWebElement loginButton2 = driver.FindElement(By.Name("loginButton"));
            Assert.IsNotNull(loginButton2);
            loginButton2.Click();
            // Assert login page is not null then type username and password then login as customer
            IWebElement loginPage2 = driver.FindElement(By.XPath("/html/body/div[1]/div/main/div/div/div/div/div[1]/h3"));
            Assert.AreEqual("Đăng nhập", loginPage2.Text);
            driver.FindElement(By.Name("userMail")).SendKeys("An0409@gmail.com");
            driver.FindElement(By.Name("password")).SendKeys("123456");
            driver.FindElement(By.Name("login")).Click();
            // Assert home page is not null and click on product type page redict button in navbar dropdown
            IWebElement dropBar = driver.FindElement(By.Id("navbarDropdown"));
            dropBar.Click();
            IWebElement itemdrop = driver.FindElement(By.XPath("//*[@id=\"navbarSupportedContent\"]/ul/li[3]/ul/li[6]"));
            itemdrop.Click();
            // Assert product type page is not null and click on add product to cart then go to cart
            IWebElement productTypePage = driver.FindElement(By.XPath("/html/body/section/center/h3"));
            Assert.AreEqual("Danh mục sản phẩm", productTypePage.Text);
            driver.FindElement(By.Id("bgnGioHang")).Click();

            IWebElement quantityProduct = driver.FindElement(By.CssSelector("span.badge.bg-dark.text-white.ms-1.rounded-pill"));
            Assert.IsNotNull(quantityProduct);

            driver.FindElement(By.CssSelector("a[href='/GioHang/GioHang']")).Click();
            //Assert that cart page and order is not null and click on order button
            Thread.Sleep(1000);
            IWebElement cartPage = driver.FindElement(By.XPath("/html/body/center/h2"));
            Assert.IsNotNull(cartPage);

            IWebElement cartItem = driver.FindElement(By.CssSelector("tr.font-italic"));
            Assert.IsNotNull(cartItem);

            driver.FindElement(By.CssSelector("input[type='submit'][value='Đặt hàng']")).Click();
            //Assert that we already go to order page then type in information then order
            IWebElement orderPage = driver.FindElement(By.XPath("/html/body/center/h2"));
            Assert.AreEqual("Trang thanh toán", orderPage.Text);

            driver.FindElement(By.Id("DiaChiNhanHang")).SendKeys("123 Đường ABC, Quận XYZ, TP.HCM");
            Thread.Sleep(1000);
            IWebElement element = driver.FindElement(By.XPath("/html/body/center/form/div/div[7]/div/input"));
            Actions actions = new Actions(driver);
            actions.MoveToElement(element).Perform();
            driver.FindElement(By.XPath("/html/body/center/form/div/div[7]/div/input")).Click();

            //Assert that the order history page is not null and the order just done is appear right
            IWebElement orderHistoryPage = driver.FindElement(By.XPath("/html/body/center/h2"));
            Assert.AreEqual("Danh sách đơn hàng", orderHistoryPage.Text);
            Thread.Sleep(1000);

            IReadOnlyCollection<IWebElement> rowsOrder = driver.FindElements(By.TagName("tr"));
            IWebElement targetRow = null;

            foreach (IWebElement row in rowsOrder)
            {
                IReadOnlyCollection<IWebElement> cells = row.FindElements(By.TagName("td"));

                if (cells.Count > 6)  // Ensure at least 7 columns exist
                {
                    string extractedName = cells.ElementAt(0).Text.Trim();
                    string extractedPrice = cells.ElementAt(4).Text.Trim();
                    string extractedAddress = cells.ElementAt(5).Text.Trim().Replace("\r", "").Replace("\n", "").Trim();

                    // Debugging output
                    Console.WriteLine($"Extracted Name: [{extractedName}]");
                    Console.WriteLine($"Extracted Price: [{extractedPrice}]");
                    Console.WriteLine($"Extracted Address: [{extractedAddress}]");

                    string expectedName = "Nguyen Van A";
                    string expectedPrice = "5,000 VNĐ";
                    string expectedAddress = "123 Đường ABC, Quận XYZ, TP.HCM";

                    if (string.Equals(extractedName, expectedName, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(extractedPrice, expectedPrice, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(extractedAddress, expectedAddress, StringComparison.OrdinalIgnoreCase))
                    {
                        targetRow = row;
                        break;
                    }
                }
            }

            if (targetRow != null)
            {
                // Assert the expected values
                IReadOnlyCollection<IWebElement> cellsCustomer = targetRow.FindElements(By.TagName("td"));

                // Now assert the data is correct for the row
                string extractedName = cellsCustomer.ElementAt(0).Text.Trim();
                string extractedPrice = cellsCustomer.ElementAt(4).Text.Trim();
                string extractedAddress = cellsCustomer.ElementAt(5).Text.Trim();

                // Clean the extracted address again before assertion
                extractedAddress = extractedAddress.Replace("\r", "").Replace("\n", "").Trim();

                Console.WriteLine($"Assert - Extracted Name: {extractedName}");
                Console.WriteLine($"Assert - Extracted Price: {extractedPrice}");
                Console.WriteLine($"Assert - Extracted Address: {extractedAddress}");

                Assert.AreEqual("Nguyen Van A", extractedName, "Họ và tên đơn không khớp!");
                Assert.AreEqual("5,000 VNĐ", extractedPrice, "Giá không khớp");
                Assert.AreEqual("123 Đường ABC, Quận XYZ, TP.HCM", extractedAddress, "Địa chỉ không khớp");
            }
            else
            {
                Assert.Fail("Không tìm thấy đơn hàng với thông tin khớp.");
            }
            driver.FindElement(By.XPath("/html/body/nav/div/div/form/ul/li/a[2]")).Click();
            // Do the login again but with admin page
            Thread.Sleep(1000);
            IWebElement loginButton3 = driver.FindElement(By.Name("loginButton"));
            Assert.IsNotNull(loginButton3);
            loginButton3.Click();

            IWebElement loginPage3 = driver.FindElement(By.XPath("/html/body/div[1]/div/main/div/div/div/div/div[1]/h3"));
            Assert.AreEqual("Đăng nhập", loginPage3.Text);
            driver.FindElement(By.Name("userMail")).SendKeys("Admin@gmail.com");
            driver.FindElement(By.Name("password")).SendKeys("123456");
            driver.FindElement(By.Name("login")).Click();

            // Assert the menu is not null then go to order management page
            IWebElement menuElement2 = driver.FindElement(By.XPath("/html/body/div[1]/div[1]/nav/div[1]/div/div[1]/h5"));
            string menuText2 = menuElement2.Text.Trim();
            Assert.IsTrue(menuText2 == "MENU");

            IWebElement productLink2 = driver.FindElement(By.XPath("/html/body/div[1]/div[1]/nav/div[1]/div/div[2]/a"));
            Assert.IsNotNull(productLink2);
            productLink2.Click();
            Thread.Sleep(1000);

            IWebElement productManagementPage2 = driver.FindElement(By.XPath("/html/body/div[1]/div[2]/main/div/h2"));
            Assert.AreEqual("Sản phẩm", productManagementPage2.Text);
            try
            {
                // Find all rows in the table
                var rows = driver.FindElements(By.TagName("tr"));

                foreach (var row in rows)
                {
                    // Find all <td> elements within the row
                    var columns = row.FindElements(By.TagName("td"));

                    // Ensure the row has enough columns to contain the quantity
                    if (columns.Count >= 5)
                    {
                        // Check if the first column contains "Cải ngọt"
                        if (columns[0].Text.Contains("Cải ngọt"))
                        {
                            // Get the quantity from the 5th column
                            string quantity = columns[4].Text.Trim();
                            Assert.AreEqual("9", quantity, "Số lượng không đúng!");
                            break; // Stop after finding the first match
                        }
                    }
                }
            }
            catch (NoSuchElementException)
            {
                Console.WriteLine("Không tìm thấy số lượng.");
            }
        }
    }
}