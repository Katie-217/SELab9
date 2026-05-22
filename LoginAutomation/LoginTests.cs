using CsvHelper;
using CsvHelper.Configuration;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Allure.NUnit;
using Allure.NUnit.Attributes;
using Allure.Net.Commons;

namespace LoginAutomation
{
    public class LoginTestData
    {
        [CsvHelper.Configuration.Attributes.Name("username")]
        public string Username { get; set; } = string.Empty;
        [CsvHelper.Configuration.Attributes.Name("password")]
        public string Password { get; set; } = string.Empty;
    }

    [AllureNUnit]
    [AllureSuite("Login Automation")]
    [AllureSubSuite("Selenium Login Tests")]
    public class LoginTests
    {
        private IWebDriver _driver = null!;
        private string _loginPagePath = null!;

        public static IEnumerable<TestCaseData> GetTestData()
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null,
                HeaderValidated = null
            };

            using var reader = new StreamReader("LoginTestData.csv");
            using var csv = new CsvReader(reader, config);
            var records = csv.GetRecords<LoginTestData>().ToList();

            foreach (var record in records)
            {
                yield return new TestCaseData(record.Username, record.Password);
            }
        }

        [SetUp]
        public void Setup()
        {
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--disable-gpu");

            _driver = new ChromeDriver(options);
            _loginPagePath = Path.Combine(Directory.GetCurrentDirectory(), "login.html");
        }

        [TearDown]
        public void TearDown()
        {
            if (_driver != null)
            {
                _driver.Quit();
                _driver.Dispose();
            }
        }

        [Test]
        [AllureFeature("Login")]
        [AllureStory("Valid Login")]
        [AllureSeverity(Allure.Net.Commons.SeverityLevel.critical)]
        public void Login_WithValidCredentials_ShouldShowSuccessMessage()
        {
            // Arrange
            _driver.Navigate().GoToUrl("file:///" + _loginPagePath.Replace("\\", "/"));

            // Act
            _driver.FindElement(By.Id("username")).SendKeys("user1");
            _driver.FindElement(By.Id("password")).SendKeys("password1");
            _driver.FindElement(By.Id("loginButton")).Click();

            // Assert
            var message = _driver.FindElement(By.Id("message"));
            Thread.Sleep(500); // Wait for message to appear
            Assert.That(message.Text, Does.Contain("Login successful"));
        }

        [Test]
        [AllureFeature("Login")]
        [AllureStory("Invalid Login")]
        [AllureSeverity(Allure.Net.Commons.SeverityLevel.normal)]
        public void Login_WithInvalidCredentials_ShouldShowErrorMessage()
        {
            // Arrange
            _driver.Navigate().GoToUrl("file:///" + _loginPagePath.Replace("\\", "/"));

            // Act
            _driver.FindElement(By.Id("username")).SendKeys("invalid_user");
            _driver.FindElement(By.Id("password")).SendKeys("wrong_password");
            _driver.FindElement(By.Id("loginButton")).Click();

            // Assert
            var message = _driver.FindElement(By.Id("message"));
            Thread.Sleep(500);
            Assert.That(message.Text, Does.Contain("Invalid username or password"));
        }

        [Test]
        [AllureFeature("Login")]
        [AllureStory("Empty Fields")]
        [AllureSeverity(Allure.Net.Commons.SeverityLevel.normal)]
        public void Login_WithEmptyFields_ShouldShowValidationMessage()
        {
            // Arrange
            _driver.Navigate().GoToUrl("file:///" + _loginPagePath.Replace("\\", "/"));

            // Act
            _driver.FindElement(By.Id("loginButton")).Click();

            // Assert
            var message = _driver.FindElement(By.Id("message"));
            Thread.Sleep(500);
            Assert.That(message.Text, Does.Contain("Please enter both username and password"));
        }

        [Test]
        [TestCaseSource(nameof(GetTestData))]
        [AllureFeature("Login")]
        [AllureStory("CSV Data-Driven Login")]
        [AllureSeverity(Allure.Net.Commons.SeverityLevel.critical)]
        public void Login_WithCsvData_ShouldLoginSuccessfully(string username, string password)
        {
            // Arrange
            _driver.Navigate().GoToUrl("file:///" + _loginPagePath.Replace("\\", "/"));

            // Act
            _driver.FindElement(By.Id("username")).SendKeys(username);
            _driver.FindElement(By.Id("password")).SendKeys(password);
            _driver.FindElement(By.Id("loginButton")).Click();

            // Assert
            var message = _driver.FindElement(By.Id("message"));
            Thread.Sleep(500);
            Assert.That(message.Text, Does.Contain("Login successful"));
        }
    }
}