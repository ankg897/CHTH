using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NUnit.Framework.Legacy;
using OfficeOpenXml;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace SeleniumLoginTests
{
    [TestClass]
    public class LoginTests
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
            driver.Quit();
        }

        [TestMethod]
        public void TestLoginScenarios()
        {
            var testCases = ReadTestCases(@"D:\LoginTestData.xlsx");
            var results = new List<LoginTestResult>();
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            foreach (var testCase in testCases)
            {
                driver.Navigate().GoToUrl("https://localhost:44373/"); // Replace with your login page URL
                IWebElement home = driver.FindElement(By.Name("loginButton"));
                Assert.IsNotNull(home);
                home.Click();
                IWebElement login = driver.FindElement(By.XPath("/html/body/div[1]/div/main/div/div/div/div/div[1]/h3"));
                ClassicAssert.That(login.Text == "Đăng nhập");

                // Input email and password
                var emailField = driver.FindElement(By.Name("userMail")); // Replace with the actual ID or selector
                var passwordField = driver.FindElement(By.Name("password")); // Replace with the actual ID or selector
                var loginButton = driver.FindElement(By.Name("login")); // Replace with the actual ID or selector

                emailField.SendKeys(testCase.UserMail);
                passwordField.SendKeys(testCase.Password);
                loginButton.Click();

                // Determine the result of the login attempt
                string actualResult;
                bool isPassed;

                if (testCase.ExpectSuccess)
                {
                    // Wait for the URL to match the homepage URL
                    wait.Until(d => d.Url.Equals("https://localhost:44373/", StringComparison.OrdinalIgnoreCase));
                    IWebElement loginSuccess = driver.FindElement(By.XPath("/html/body/nav/div/div/form/ul/li/a[2]"));
                    Assert.IsNotNull(loginSuccess);
                    actualResult = "Đăng nhập thành công và chuyển qua trang chủ"; // Set the success message
                    isPassed = true; // Login is successful
                }
                else
                {
                    // Wait for the error message to be visible
                    var errorMessageElement = wait.Until(d => d.FindElement(By.CssSelector("p.text-danger")));
                    actualResult = errorMessageElement.Text; // Set the actual error message
                    isPassed = actualResult.Trim().Equals(testCase.ExpectedErrorMessage.Trim(), StringComparison.OrdinalIgnoreCase);
                }

                // Add debugging information
                Console.WriteLine($"Test Case: {testCase.TestCaseName}");
                Console.WriteLine($"Expected: {testCase.ExpectedErrorMessage}");
                Console.WriteLine($"Actual: {actualResult}");
                Console.WriteLine($"Is Passed: {isPassed}");

                results.Add(new LoginTestResult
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

        private List<LoginTestCase> ReadTestCases(string filePath)
        {
            var testCases = new List<LoginTestCase>();
            FileInfo fileInfo = new FileInfo(filePath);

            using (var package = new ExcelPackage(fileInfo))
            {
                var worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;

                for (int row = 2; row <= rowCount; row++) // Assuming the first row is the header
                {
                    var testCase = new LoginTestCase
                    {
                        UserMail = worksheet.Cells[row, 1].Text,
                        Password = worksheet.Cells[row, 2].Text,
                        ExpectedErrorMessage = worksheet.Cells[row, 3].Text,
                        TestCaseName = worksheet.Cells[row, 4].Text,
                        ExpectSuccess = worksheet.Cells[row, 5].Text.Equals("Yes", StringComparison.OrdinalIgnoreCase)
                    };
                    testCases.Add(testCase);
                }
            }

            return testCases;
        }

        private void ExportResults(List<LoginTestResult> results)
        {
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Results");

                // Add headers
                worksheet.Cells[1, 1].Value = "Test Case";
                worksheet.Cells[1, 2].Value = "Passed";
                worksheet.Cells[1, 3].Value = "Actual Result";

                // Add data
                for (int i = 0; i < results.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = results[i].TestCaseName;
                    worksheet.Cells[i + 2, 2].Value = results[i].IsPassed;
                    worksheet.Cells[i + 2, 3].Value = results[i].ActualResult;
                }

                // Save the file
                var fileInfo = new FileInfo(@"D:\LoginTestResults.xlsx");
                package.SaveAs(fileInfo);
            }
        }
    }

    public class LoginTestCase
    {
        public string UserMail { get; set; }
        public string Password { get; set; }
        public string ExpectedErrorMessage { get; set; }
        public string TestCaseName { get; set; }
        public bool ExpectSuccess { get; set; }
    }

    public class LoginTestResult
    {
        public string TestCaseName { get; set; }
        public bool IsPassed { get; set; }
        public string ActualResult { get; set; }
    }
}