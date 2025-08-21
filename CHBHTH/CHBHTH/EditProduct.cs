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

namespace SeleniumEditProductTests
{
    [TestClass]
    public class EditProductTest
    {
        private static IWebDriver driver;

        [ClassInitialize]
        public static void ClassInitialize(Microsoft.VisualStudio.TestTools.UnitTesting.TestContext context)
        {
            // Initialize the WebDriver once for all tests
            driver = new ChromeDriver();
        }

        [ClassCleanup]
        public static void ClassCleanup()
        {
            // Quit the WebDriver after all tests are done
            driver?.Quit();
        }

        [TestMethod]
        public void EditProductScenarios()
        {
            var testCases = ReadTestCases(@"D:\EditProductTestData.xlsx");
            var results = new List<EditProductTestResult>();
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            driver.Navigate().GoToUrl("https://localhost:44373/");
            IWebElement home = driver.FindElement(By.Name("loginButton"));
            Assert.IsNotNull(home);
            home.Click();
            IWebElement login = driver.FindElement(By.XPath("/html/body/div[1]/div/main/div/div/div/div/div[1]/h3"));
            ClassicAssert.That(login.Text == "Đăng nhập");
            driver.FindElement(By.Id("userMail")).SendKeys("Admin@gmail.com");
            driver.FindElement(By.Id("password")).SendKeys("123456");
            driver.FindElement(By.Id("registerGo")).Click();

            IWebElement menuElement = driver.FindElement(By.XPath("/html/body/div[1]/div[1]/nav/div[1]/div/div[1]/h5"));
            string menuText = menuElement.Text.Trim();
            Assert.IsTrue(menuText == "MENU");

            IWebElement sanPhamLink = driver.FindElement(By.XPath("/html/body/div[1]/div[1]/nav/div[1]/div/div[2]/a"));
            Assert.IsNotNull(sanPhamLink);
            sanPhamLink.Click();

            foreach (var testCase in testCases)
            {
                IWebElement productPage = driver.FindElement(By.XPath("/html/body/div[1]/div[2]/main/div/h2"));
                Assert.IsNotNull(productPage);
                driver.FindElement(By.CssSelector("a[href*='/Admin/SanPhams/Details']")).Click();

                IWebElement infoProdcut = driver.FindElement(By.XPath("/html/body/div[1]/div[2]/main/div/h2"));
                Assert.IsNotNull(infoProdcut);
                driver.FindElement(By.XPath("/html/body/div[1]/div[2]/main/div/button[2]")).Click();

                // Input information
                var nameField = driver.FindElement(By.Name("TenSP"));
                var priceField = driver.FindElement(By.Name("GiaBan"));
                var quantityField = driver.FindElement(By.Name("Soluong"));
                var descriptionField = driver.FindElement(By.Name("MoTa"));
                var categoryDropdown = new SelectElement(driver.FindElement(By.Name("MaLoai")));
                var supplierDropdown = new SelectElement(driver.FindElement(By.Name("MaNCC")));
                var imageField = driver.FindElement(By.Name("AnhSP"));
                var editButton = driver.FindElement(By.ClassName("btn-success"));

                nameField.Clear();
                nameField.SendKeys(testCase.Name);
                priceField.Clear();
                priceField.SendKeys(testCase.Price);
                quantityField.Clear();
                quantityField.SendKeys(testCase.Quantity);
                descriptionField.Clear();
                descriptionField.SendKeys(testCase.Description);
                categoryDropdown.SelectByText(testCase.Category);
                Thread.Sleep(1000);
                supplierDropdown.SelectByText(testCase.Supplier);
                imageField.Clear();
                imageField.SendKeys(testCase.Image);
                editButton.Click();
                Thread.Sleep(1000);

                // Determine the result of the edit product attempt
                string actualResult;
                bool isPassed = false;

                if (testCase.ExpectSuccess)
                {
                    try
                    {
                        // Wait for the product to appear in the product list
                        driver.Navigate().GoToUrl("https://localhost:44373/Admin/SanPhams");
                        var productElement = wait.Until(d =>
      d.FindElement(By.XPath($"//td[contains(text(), '{testCase.Name}')]")));

                        // Verify that the product details are correct
                        var productRow = productElement.FindElement(By.XPath(".."));
                        var productDetails = productRow.FindElements(By.TagName("td")).Select(td => td.Text.Trim()).ToList();

                        string NormalizePrice(string price) => new string(price.Where(char.IsDigit).ToArray());


                        isPassed = productDetails[0] == testCase.Name &&
                                   productDetails[1] == testCase.Category &&
                                   productDetails[2] == testCase.Supplier &&
           NormalizePrice(productDetails[3]) == NormalizePrice(testCase.Price) &&
                                   productDetails[4] == testCase.Quantity &&
                                   productDetails[5] == testCase.Description;

                        actualResult = isPassed ? "Sửa sản phẩm thành công." : "Thông tin sản phẩm không khớp.";
                    }
                    catch (NoSuchElementException)
                    {
                        actualResult = "Không tìm thấy sản phẩm.";
                        isPassed = false;
                    }
                }
                else
                {
                    // Handle validation errors
                    var errorMessageElements = wait.Until(d =>
                        d.FindElements(By.CssSelector("span.field-validation-error.text-danger")));

                    var actualErrorMessages = errorMessageElements.Select(e => e.Text.Trim()).ToList();

                    var expectedErrorMessages = testCase.ExpectedErrorMessage.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(e => e.Trim()).ToList();

                    isPassed = expectedErrorMessages.All(expected =>
                        actualErrorMessages.Any(actual =>
                            actual.Equals(expected, StringComparison.OrdinalIgnoreCase)));

                    actualResult = "Sửa sản phẩm thất bại.";

                    // Check if the product was added when it was not expected to be
                    if (isPassed)
                    {
                        try
                        {
                            driver.Navigate().GoToUrl("https://localhost:44373/Admin/SanPhams");
                            WebDriverWait shortWait = new WebDriverWait(driver, TimeSpan.FromSeconds(2));
                            var productElement = shortWait.Until(d =>
                                d.FindElement(By.XPath($"//td[contains(text(), '{testCase.Name}')]")));

                            // If the product is found, it means the product was added successfully
                            actualResult = "Sửa sản phẩm thành công.";
                            isPassed = false;
                        }
                        catch (WebDriverTimeoutException)
                        {
                            // Product was not added, which is the expected outcome
                        }
                    }
                }

                results.Add(new EditProductTestResult
                {
                    TestCaseName = testCase.TestCaseName,
                    IsPassed = isPassed,
                    ActualResult = actualResult
                });
            }

            // Export results to Excel
            ExportResults(results);

            // Assert that all test cases passed
            foreach (var result in results)
            {
                Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(result.IsPassed, $"Test case '{result.TestCaseName}' failed. Actual result: {result.ActualResult}");
            }
        }

        private void ExportResults(List<EditProductTestResult> results)
        {
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Results");

                // Add headers
                worksheet.Cells[1, 1].Value = "Test Case";
                worksheet.Cells[1, 2].Value = "Passed";
                worksheet.Cells[1, 3].Value = "Actual Result";

                // Add data
                int rowIndex = 2;
                foreach (var result in results)
                {
                    worksheet.Cells[rowIndex, 1].Value = result.TestCaseName;
                    worksheet.Cells[rowIndex, 2].Value = result.IsPassed;
                    worksheet.Cells[rowIndex, 3].Value = result.ActualResult;
                    rowIndex++;
                }

                // Save the file
                var fileInfo = new FileInfo(@"D:\EditProductTestResult.xlsx");
                package.SaveAs(fileInfo);
            }
        }

        private List<EditProductTestCase> ReadTestCases(string filePath)
        {
            var testCases = new List<EditProductTestCase>();
            FileInfo fileInfo = new FileInfo(filePath);

            // Check if the file exists
            if (!fileInfo.Exists)
            {
                throw new FileNotFoundException($"The file '{filePath}' was not found.");
            }

            using (var package = new ExcelPackage(fileInfo))
            {
                // Check if there are any worksheets in the Excel file
                if (package.Workbook.Worksheets.Count == 0)
                {
                    throw new InvalidOperationException("The Excel file does not contain any worksheets.");
                }

                // Access the first worksheet
                var worksheet = package.Workbook.Worksheets[0];

                // Check if the worksheet is null
                if (worksheet == null)
                {
                    throw new InvalidOperationException("The first worksheet in the Excel file is null.");
                }

                // Read data from the worksheet
                int rowCount = worksheet.Dimension?.Rows ?? 0;

                if (rowCount <= 1)
                {
                    throw new InvalidOperationException("The worksheet does not contain any data rows.");
                }

                for (int row = 2; row <= rowCount; row++) // Assuming the first row is the header
                {
                    var testCase = new EditProductTestCase
                    {
                        Name = worksheet.Cells[row, 1].Text,
                        Price = worksheet.Cells[row, 2].Text,
                        Quantity = worksheet.Cells[row, 3].Text,
                        Description = worksheet.Cells[row, 4].Text,
                        Category = worksheet.Cells[row, 5].Text,
                        Supplier = worksheet.Cells[row, 6].Text,
                        Image = worksheet.Cells[row, 7].Text,
                        ExpectedErrorMessage = worksheet.Cells[row, 8].Text,
                        TestCaseName = worksheet.Cells[row, 9].Text,
                        ExpectSuccess = worksheet.Cells[row, 10].Text.Equals("Yes", StringComparison.OrdinalIgnoreCase)
                    };

                    // Handle empty cells for mandatory field
                    testCases.Add(testCase);
                }
            }

            return testCases;
        }

        public class EditProductTestCase
        {
            public string Name { get; set; }
            public string Price { get; set; }
            public string Quantity { get; set; }
            public string Description { get; set; }
            public string Category { get; set; }
            public string Supplier { get; set; }
            public string Image { get; set; }
            public string ExpectedErrorMessage { get; set; }
            public string TestCaseName { get; set; }
            public bool ExpectSuccess { get; set; }
        }

        public class EditProductTestResult
        {
            public string TestCaseName { get; set; }
            public bool IsPassed { get; set; }
            public string ActualResult { get; set; }
        }
    }
}