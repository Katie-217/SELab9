using CsvHelper;
using CsvHelper.Configuration;
using Xunit;
using System.IO;
using System.Globalization;
using BankAccountApp;

namespace BankAccountTests
{
    public class BankAccountTestData
    {
        [CsvHelper.Configuration.Attributes.Name("customerName")]
        public string CustomerName { get; set; } = string.Empty;
        [CsvHelper.Configuration.Attributes.Name("initialBalance")]
        public decimal InitialBalance { get; set; }
        [CsvHelper.Configuration.Attributes.Name("debitAmount")]
        public decimal DebitAmount { get; set; }
        [CsvHelper.Configuration.Attributes.Name("expectedBalance")]
        public string ExpectedBalance { get; set; } = string.Empty;
    }

    public class BankAccountCsvTests
    {
        public static IEnumerable<object[]> GetTestData()
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null,
                HeaderValidated = null
            };

            using var reader = new StreamReader("BankAccountTestData.csv");
            using var csv = new CsvReader(reader, config);
            var records = csv.GetRecords<BankAccountTestData>().ToList();

            foreach (var record in records)
            {
                yield return new object[]
                {
                    record.CustomerName,
                    record.InitialBalance,
                    record.DebitAmount,
                    record.ExpectedBalance
                };
            }
        }

        [Theory]
        [MemberData(nameof(GetTestData))]
        public void Debit_FromCsv_ShouldReturnExpectedResult(
            string customerName, decimal initialBalance, decimal debitAmount, string expectedBalance)
        {
            // Arrange
            var account = new BankAccount(customerName, initialBalance);

            if (expectedBalance == "Insufficient funds")
            {
                // Act & Assert - expect exception
                var exception = Assert.Throws<InvalidOperationException>(() => account.Debit(debitAmount));
                Assert.Equal("Insufficient funds", exception.Message);
            }
            else
            {
                // Act
                account.Debit(debitAmount);

                // Assert
                decimal expected = decimal.Parse(expectedBalance, CultureInfo.InvariantCulture);
                Assert.Equal(expected, account.Balance);
            }
        }
    }
}