using CsvHelper;
using CsvHelper.Configuration;
using Xunit;
using System.IO;
using System.Globalization;
using BasicMath;

namespace BasicMathTests
{
    public class TestData
    {
        public int A { get; set; }
        public int B { get; set; }
        public double Expected { get; set; }
    }

    public class CalculatorCsvTests
    {
        private readonly BasicMaths _basicMaths = new BasicMaths();

        public static IEnumerable<object[]> GetTestData(string csvFile)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null,
                HeaderValidated = null
            };

            using var reader = new StreamReader(csvFile);
            using var csv = new CsvReader(reader, config);
            var records = csv.GetRecords<TestData>().ToList();

            foreach (var record in records)
            {
                yield return new object[] { (double)record.A, (double)record.B, record.Expected };
            }
        }

        [Theory]
        [MemberData(nameof(GetTestData), parameters: "add_testdata.csv")]
        public void Add_ShouldReturnCorrectResult(double a, double b, double expected)
        {
            var result = _basicMaths.Add(a, b);
            Assert.Equal(expected, result);
        }

        [Theory]
        [MemberData(nameof(GetTestData), parameters: "subtract_testdata.csv")]
        public void Subtract_ShouldReturnCorrectResult(double a, double b, double expected)
        {
            var result = _basicMaths.Subtract(a, b);
            Assert.Equal(expected, result);
        }

        [Theory]
        [MemberData(nameof(GetTestData), parameters: "multiply_testdata.csv")]
        public void Multiply_ShouldReturnCorrectResult(double a, double b, double expected)
        {
            var result = _basicMaths.Multiply(a, b);
            Assert.Equal(expected, result);
        }

        [Theory]
        [MemberData(nameof(GetTestData), parameters: "divide_testdata.csv")]
        public void Divide_ShouldReturnCorrectResult(double a, double b, double expected)
        {
            var result = _basicMaths.Divide(a, b);
            Assert.Equal(expected, result);
        }
    }
}