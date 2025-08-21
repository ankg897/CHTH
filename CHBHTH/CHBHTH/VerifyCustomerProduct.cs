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

namespace VerifyCustomerProduct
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
        public void IntegrateVerifyCustomerProduct()
        {
            // Open the website
            driver.Navigate().GoToUrl("https://localhost:44373/");
            // Assert home page is not null and click on login page redict button
            IWebElement loginButton = driver.FindElement(By.Name("loginButton"));
            Assert.IsNotNull(loginButton);
            loginButton.Click();
            // Assert login page is not null then type username and password then login as customer
            IWebElement loginPage = driver.FindElement(By.XPath("/html/body/div[1]/div/main/div/div/div/div/div[1]/h3"));
            Assert.AreEqual("Đăng nhập", loginPage.Text);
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

            IReadOnlyCollection<IWebElement> rows = driver.FindElements(By.TagName("tr"));
            IWebElement targetRow = null;

            foreach (IWebElement row in rows)
            {
                IReadOnlyCollection<IWebElement> cells = row.FindElements(By.TagName("td"));

                if (cells.Count > 6)  // Ensure at least 7 columns exist
                {
                    string extractedName = cells.ElementAt(0).Text.Trim();
                    string extractedStatus = cells.ElementAt(2).Text.Trim();
                    string extractedPrice = cells.ElementAt(4).Text.Trim();
                    string extractedAddress = cells.ElementAt(5).Text.Trim().Replace("\r", "").Replace("\n", "").Trim();

                    string expectedName = "Nguyen Van A";
                    string expectedStatus = "Đang chờ xác nhận";
                    string expectedPrice = "5,000 VNĐ";
                    string expectedAddress = "123 Đường ABC, Quận XYZ, TP.HCM";

                    if (string.Equals(extractedName, expectedName, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(extractedStatus, expectedStatus, StringComparison.OrdinalIgnoreCase) &&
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
                string extractedStatus = cellsCustomer.ElementAt(2).Text.Trim();
                string extractedPrice = cellsCustomer.ElementAt(4).Text.Trim();
                string extractedAddress = cellsCustomer.ElementAt(5).Text.Trim();

                // Clean the extracted address again before assertion
                extractedAddress = extractedAddress.Replace("\r", "").Replace("\n", "").Trim();

                Assert.AreEqual("Nguyen Van A", extractedName, "Họ và tên đơn không khớp!");
                Assert.AreEqual("Đang chờ xác nhận", extractedStatus, "Trạng thái đơn hàng không khớp!");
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
            IWebElement loginButton2 = driver.FindElement(By.Name("loginButton"));
            Assert.IsNotNull(loginButton2);
            loginButton2.Click();

            IWebElement loginPage2 = driver.FindElement(By.XPath("/html/body/div[1]/div/main/div/div/div/div/div[1]/h3"));
            Assert.AreEqual("Đăng nhập", loginPage2.Text);
            driver.FindElement(By.Name("userMail")).SendKeys("Admin@gmail.com");
            driver.FindElement(By.Name("password")).SendKeys("123456");
            driver.FindElement(By.Name("login")).Click();

            // Assert the menu is not null then go to order management page
            IWebElement menuElement = driver.FindElement(By.XPath("/html/body/div[1]/div[1]/nav/div[1]/div/div[1]/h5"));
            string menuText = menuElement.Text.Trim();
            Assert.IsTrue(menuText == "MENU");

            IWebElement orderLink = driver.FindElement(By.XPath("/html/body/div[1]/div[1]/nav/div[1]/div/div[7]/a"));
            Assert.IsNotNull(orderLink);
            orderLink.Click();
            Thread.Sleep(1000);
            // Assert the order management page is not null then make sure the order custome make appear here
            IWebElement orderManagementPage = driver.FindElement(By.XPath("/html/body/div[1]/div[2]/main/div/h2"));
            Assert.AreEqual("Đơn hàng", orderManagementPage.Text);

            IReadOnlyCollection<IWebElement> rowsAdmin = driver.FindElements(By.TagName("tr"));
            IWebElement targetRowAdmin = null;

            foreach (IWebElement rowAdmin in rowsAdmin)
            {
                IReadOnlyCollection<IWebElement> cellsAdmin = rowAdmin.FindElements(By.TagName("td"));

                if (cellsAdmin.Count >= 7)  // Ensure at least 7 columns exist
                {
                    string extractedNameAdmin = cellsAdmin.ElementAt(1).Text.Trim();
                    string extractedStatusAdmin = cellsAdmin.ElementAt(3).Text.Trim();
                    string extractedAddressAdmin = cellsAdmin.ElementAt(5).Text.Trim().Replace("\r", "").Replace("\n", "").Trim();
                    string extractedPriceAdmin = cellsAdmin.ElementAt(6).Text.Trim();

                    string expectedNameAdmin = "Nguyen Van A";
                    string expectedStatusAdmin = "Đang chờ xác nhận";
                    string expectedAddressAdmin = "123 Đường ABC, Quận XYZ, TP.HCM";
                    string expectedPriceAdmin = "5,000 VNĐ";

                    if (string.Equals(extractedNameAdmin, expectedNameAdmin, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(extractedStatusAdmin, expectedStatusAdmin, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(extractedAddressAdmin, expectedAddressAdmin, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(extractedPriceAdmin, expectedPriceAdmin, StringComparison.OrdinalIgnoreCase))
                    {
                        targetRowAdmin = rowAdmin;
                        break;
                    }
                }
            }

            if (targetRowAdmin != null)  // ✅ Correct variable name
            {
                // Re-locate cells before extracting data to avoid stale element reference
                IReadOnlyCollection<IWebElement> cellsAdmin = targetRowAdmin.FindElements(By.TagName("td"));

                Console.WriteLine("Total columns found in Admin Order Table: " + cellsAdmin.Count);

                // Ensure enough columns exist before extracting values
                if (cellsAdmin.Count >= 7)
                {
                    string extractedNameAdmin = cellsAdmin.ElementAt(1).Text.Trim();
                    string extractedStatusAdmin = cellsAdmin.ElementAt(3).Text.Trim();
                    string extractedAddressAdmin = cellsAdmin.ElementAt(5).Text.Trim();
                    string extractedPriceAdmin = cellsAdmin.ElementAt(6).Text.Trim();

                    Assert.AreEqual("Nguyen Van A", extractedNameAdmin, "Họ và tên đơn không khớp!");
                    Assert.AreEqual("Đang chờ xác nhận", extractedStatusAdmin, "Trạng thái đơn hàng không khớp!");
                    Assert.AreEqual("123 Đường ABC, Quận XYZ, TP.HCM", extractedAddressAdmin, "Địa chỉ không khớp");
                    Assert.AreEqual("5,000 VNĐ", extractedPriceAdmin, "Giá không khớp");

                    IWebElement xemButton = cellsAdmin.ElementAt(7).FindElement(By.LinkText("Xem"));
                    xemButton.Click();
                }
                else
                {
                    Assert.Fail($"Không tìm thấy đủ số cột trong dòng! Expected: 7, Found: {cellsAdmin.Count}");
                }
            }
            else
            {
                Assert.Fail("Không tìm thấy dòng dữ liệu khớp trong Admin Order Table!");
            }
            // Assert that the order detail page is not null and the information is correct then click on verify order
            IWebElement orderDetailPage = driver.FindElement(By.XPath("/html/body/div[1]/div[2]/main/div/h2"));
            Assert.AreEqual("Chi tiết đơn hàng", orderDetailPage.Text);
            IWebElement orderDetailName = driver.FindElement(By.XPath("/html/body/div[1]/div[2]/main/div/div/dl/dd[1]"));
            Assert.AreEqual("Nguyen Van A", orderDetailName.Text, "Họ và tên chi tiết đơn hàng không khớp!");
            IWebElement orderDetailStatus = driver.FindElement(By.XPath("/html/body/div[1]/div[2]/main/div/div/dl/dd[3]/div"));
            Assert.AreEqual("Đang chờ xác nhận", orderDetailStatus.Text, "Trạng thái chi tiết đơn hàng không khớp!");
            IWebElement orderDetailAddress = driver.FindElement(By.XPath("/html/body/div[1]/div[2]/main/div/div/dl/dd[5]"));
            Assert.AreEqual("123 Đường ABC, Quận XYZ, TP.HCM", orderDetailAddress.Text, "Địa chỉ chi tiết đơn hàng không khớp!");
            IWebElement orderDetailPrice = driver.FindElement(By.XPath("/html/body/div[1]/div[2]/main/div/div/dl/dd[6]"));
            Assert.AreEqual("5,000 VNĐ", orderDetailPrice.Text, "Giá chi tiết đơn hàng không khớp!");
            driver.FindElement(By.XPath("/html/body/div[1]/div[2]/main/div/button[1]/a")).Click();

            Thread.Sleep(1000);

            IReadOnlyCollection<IWebElement> rowsAdminAfterVerify = driver.FindElements(By.TagName("tr"));
            IWebElement targetRowAdminAfterVerify = null;

            foreach (IWebElement rowAdminAfterVerify in rowsAdminAfterVerify)
            {
                IReadOnlyCollection<IWebElement> cellsAdminAfterVerify = rowAdminAfterVerify.FindElements(By.TagName("td"));

                if (cellsAdminAfterVerify.Count >= 7)  // Ensure at least 7 columns exist
                {
                    string extractedNameAdminAfterVerify = cellsAdminAfterVerify.ElementAt(1).Text.Trim();
                    string extractedStatusAdminAfterVerify = cellsAdminAfterVerify.ElementAt(3).Text.Trim();
                    string extractedAddressAdminAfterVerify = cellsAdminAfterVerify.ElementAt(5).Text.Trim().Replace("\r", "").Replace("\n", "").Trim();
                    string extractedPriceAdminAfterVerify = cellsAdminAfterVerify.ElementAt(6).Text.Trim();

                    string expectedNameAdminAfterVerify = "Nguyen Van A";
                    string expectedStatusAdminAfterVerify = "Đã xác nhận";
                    string expectedAddressAdminAfterVerify = "123 Đường ABC, Quận XYZ, TP.HCM";
                    string expectedPriceAdminAfterVerify = "5,000 VNĐ";

                    if (string.Equals(extractedNameAdminAfterVerify, expectedNameAdminAfterVerify, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(extractedStatusAdminAfterVerify, expectedStatusAdminAfterVerify, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(extractedAddressAdminAfterVerify, expectedAddressAdminAfterVerify, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(extractedPriceAdminAfterVerify, expectedPriceAdminAfterVerify, StringComparison.OrdinalIgnoreCase))
                    {
                        targetRowAdminAfterVerify = rowAdminAfterVerify;
                        break;
                    }
                }
            }

            if (targetRowAdminAfterVerify != null)  // ✅ Correct variable name
            {
                // Re-locate cells before extracting data to avoid stale element reference
                IReadOnlyCollection<IWebElement> cellsAdminAfterVerify = targetRowAdminAfterVerify.FindElements(By.TagName("td"));

                Console.WriteLine("Total columns found in Admin Order Table: " + cellsAdminAfterVerify.Count);

                // Ensure enough columns exist before extracting values
                if (cellsAdminAfterVerify.Count >= 7)
                {
                    string extractedNameAdminAfterVerify = cellsAdminAfterVerify.ElementAt(1).Text.Trim();
                    string extractedStatusAdminAfterVerify = cellsAdminAfterVerify.ElementAt(3).Text.Trim();
                    string extractedAddressAdminAfterVerify = cellsAdminAfterVerify.ElementAt(5).Text.Trim();
                    string extractedPriceAdminAfterVerify = cellsAdminAfterVerify.ElementAt(6).Text.Trim();

                    Assert.AreEqual("Nguyen Van A", extractedNameAdminAfterVerify, "Họ và tên đơn không khớp!");
                    Assert.AreEqual("Đã xác nhận", extractedStatusAdminAfterVerify, "Trạng thái đơn hàng không khớp!");
                    Assert.AreEqual("123 Đường ABC, Quận XYZ, TP.HCM", extractedAddressAdminAfterVerify, "Địa chỉ không khớp");
                    Assert.AreEqual("5,000 VNĐ", extractedPriceAdminAfterVerify, "Giá không khớp");
                }
                else
                {
                    Assert.Fail($"Không tìm thấy đủ số cột trong dòng! Expected: 7, Found: {cellsAdminAfterVerify.Count}");
                }
            }
            else
            {
                Assert.Fail("Không tìm thấy dòng dữ liệu khớp trong Admin Order Table!");
            }
        }
    }
}