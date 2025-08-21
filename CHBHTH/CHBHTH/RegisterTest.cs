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

namespace SeleniumRegisterTests
{
    [TestClass]
    public class RegisterTest
    {
        private static IWebDriver driver;

        [ClassInitialize]
        public static void ClassInitialize(TestContext context)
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
        public void TestRegisterScenarios()
        {
            var testCases = ReadTestCases(@"D:\RegisterTestData.xlsx");
            var results = new List<RegisterTestResult>();
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            foreach (var testCase in testCases)
            {
                driver.Navigate().GoToUrl("https://localhost:44373/");
                IWebElement home = driver.FindElement(By.Name("loginButton"));
                Assert.IsNotNull(home);
                home.Click();
                IWebElement login = driver.FindElement(By.XPath("/html/body/div[1]/div/main/div/div/div/div/div[1]/h3"));
                ClassicAssert.That(login.Text == "Đăng nhập");
                driver.FindElement(By.XPath("/html/body/div[1]/div/main/div/div/div/div/div[3]/div/a")).Click();

                // Input email and password
                var nameField = driver.FindElement(By.Name("HoTen"));
                var phoneField = driver.FindElement(By.Name("Dienthoai"));
                var addressField = driver.FindElement(By.Name("Diachi"));
                var emailField = driver.FindElement(By.Name("Email"));
                var passwordField = driver.FindElement(By.Name("Matkhau"));
                var registerButton = driver.FindElement(By.Name("registerButton"));

                nameField.SendKeys(testCase.Name);
                phoneField.SendKeys(testCase.Phone);
                addressField.SendKeys(testCase.Address);
                emailField.SendKeys(testCase.Email);
                passwordField.SendKeys(testCase.Password);
                registerButton.Click();

                // Determine the result of the registration attempt
                string actualResult;
                bool isPassed = false;

                if (testCase.ExpectSuccess)
                {
                    try
                    {
                        // Wait for a success message or an "email already exists" message
                        var messageElement = wait.Until(d =>
                            d.FindElement(By.CssSelector("p.text-success#success")));

                        // Get the actual message text
                        actualResult = messageElement.Text;

                        // Check if the message indicates success or an error
                        if (actualResult.Trim().Equals("Đăng kí thành công. Đăng nhập ngay", StringComparison.OrdinalIgnoreCase))
                        {
                            isPassed = true; // Registration succeeded
                        }
                        else if (actualResult.Trim().Equals("Email đã tồn tại! Vui lòng chọn 1 email khác", StringComparison.OrdinalIgnoreCase))
                        {
                            isPassed = false; // Registration failed due to duplicate email
                            actualResult = "Email already exists.";
                        }
                    }
                    catch (NoSuchElementException)
                    {
                        // Fallback: Check for URL change
                        wait.Until(d => d.Url.Equals("https://localhost:44373/", StringComparison.OrdinalIgnoreCase));
                        actualResult = "Redirected to homepage after successful registration.";
                        isPassed = true;
                    }
                }
                else
                {
                    // Handle validation errors
                    var errorMessageElements = wait.Until(d =>
                        d.FindElements(By.CssSelector("span.field-validation-valid.text-danger")));

                    var actualErrorMessages = errorMessageElements.Select(e => e.Text.Trim()).ToList();

                    var expectedErrorMessages = testCase.ExpectedErrorMessage.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(e => e.Trim()).ToList();

                    isPassed = expectedErrorMessages.All(expected =>
                        actualErrorMessages.Any(actual =>
                            actual.Equals(expected, StringComparison.OrdinalIgnoreCase)));

                    actualResult = "Đăng ký không thành công";
                }

                // Set IsPassed based on ExpectSuccess and actual result
                if (testCase.ExpectSuccess)
                {
                    isPassed = isPassed; // Keep the original value of isPassed
                }
                else
                {
                    isPassed = !isPassed; // Invert the value of isPassed
                }

                results.Add(new RegisterTestResult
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

        private void ExportResults(List<RegisterTestResult> results)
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
                var fileInfo = new FileInfo(@"D:\RegisterTestResults.xlsx");
                package.SaveAs(fileInfo);
            }
        }

        private List<RegisterTestCase> ReadTestCases(string filePath)
        {
            var testCases = new List<RegisterTestCase>();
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
                    var testCase = new RegisterTestCase
                    {
                        Name = worksheet.Cells[row, 1].Text,
                        Phone = worksheet.Cells[row, 2].Text,
                        Address = worksheet.Cells[row, 3].Text,
                        Email = worksheet.Cells[row, 4].Text,
                        Password = worksheet.Cells[row, 5].Text,
                        ExpectedErrorMessage = worksheet.Cells[row, 6].Text,
                        TestCaseName = worksheet.Cells[row, 7].Text,
                        ExpectSuccess = worksheet.Cells[row, 8].Text.Equals("Yes", StringComparison.OrdinalIgnoreCase)
                    };

                    // Handle empty cells for mandatory fields
                    if (string.IsNullOrWhiteSpace(testCase.Name) ||
                        string.IsNullOrWhiteSpace(testCase.Email) ||
                        string.IsNullOrWhiteSpace(testCase.Password))
                    {
                        continue;
                    }

                    testCases.Add(testCase);
                }
            }

            return testCases;
        }

        public class RegisterTestCase
        {
            public string Name { get; set; }
            public string Phone { get; set; }
            public string Address { get; set; }
            public string Email { get; set; }
            public string Password { get; set; }
            public string ExpectedErrorMessage { get; set; }
            public string TestCaseName { get; set; }
            public bool ExpectSuccess { get; set; }
        }

        public class RegisterTestResult
        {
            public string TestCaseName { get; set; }
            public bool IsPassed { get; set; }
            public string ActualResult { get; set; }
        }
    }
}