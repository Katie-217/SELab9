using Xunit;
using BasicMath;

namespace BasicMathTests
{
    public class BasicMathsTests
    {
        private readonly BasicMaths _basicMaths = new BasicMaths();

        // ==================== ADD TESTS ====================
        
        [Theory]
        [InlineData(1, 1, 2)]           // EP: positive numbers
        [InlineData(-1, -1, -2)]        // EP: negative numbers
        [InlineData(0, 0, 0)]           // EP: zero
        [InlineData(5, 3, 8)]           // EP: positive numbers
        [InlineData(-5, 3, -2)]         // EP: mixed signs
        public void Add_EP_ShouldReturnCorrectResult(double num1, double num2, double expected)
        {
            var result = _basicMaths.Add(num1, num2);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(int.MaxValue, 1, (double)int.MaxValue + 1)]  // BVA: overflow
        [InlineData(int.MinValue, -1, (double)int.MinValue - 1)] // BVA: underflow
        public void Add_BVA_ShouldHandleEdgeCases(double num1, double num2, double expected)
        {
            var result = _basicMaths.Add(num1, num2);
            Assert.Equal(expected, result);
        }

        // ==================== SUBTRACT TESTS ====================

        [Theory]
        [InlineData(5, 3, 2)]           // EP: positive numbers
        [InlineData(-5, -3, -2)]        // EP: negative numbers
        [InlineData(0, 0, 0)]           // EP: zero
        [InlineData(3, 5, -2)]          // EP: result negative
        public void Subtract_EP_ShouldReturnCorrectResult(double num1, double num2, double expected)
        {
            var result = _basicMaths.Subtract(num1, num2);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(int.MinValue, 1, (double)int.MinValue - 1)]  // BVA: underflow
        [InlineData(int.MaxValue, -1, (double)int.MaxValue + 1)] // BVA: overflow
        public void Subtract_BVA_ShouldHandleEdgeCases(double num1, double num2, double expected)
        {
            var result = _basicMaths.Subtract(num1, num2);
            Assert.Equal(expected, result);
        }

        // ==================== MULTIPLY TESTS ====================

        [Theory]
        [InlineData(2, 3, 6)]           // EP: positive numbers
        [InlineData(-2, -3, 6)]         // EP: negative numbers (result positive)
        [InlineData(0, 5, 0)]           // EP: zero
        [InlineData(-2, 3, -6)]         // EP: mixed signs
        public void Multiply_EP_ShouldReturnCorrectResult(double num1, double num2, double expected)
        {
            var result = _basicMaths.Multiply(num1, num2);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(int.MaxValue, 1, (double)int.MaxValue)]  // BVA: max value * 1
        [InlineData(int.MinValue, 1, (double)int.MinValue)]  // BVA: min value * 1
        public void Multiply_BVA_ShouldHandleEdgeCases(double num1, double num2, double expected)
        {
            var result = _basicMaths.Multiply(num1, num2);
            Assert.Equal(expected, result);
        }

        // ==================== DIVIDE TESTS ====================

        [Theory]
        [InlineData(6, 3, 2)]           // EP: positive numbers
        [InlineData(-6, -3, 2)]         // EP: negative numbers (result positive)
        [InlineData(0, 1, 0)]           // EP: zero dividend
        [InlineData(-6, 3, -2)]         // EP: mixed signs
        public void Divide_EP_ShouldReturnCorrectResult(double num1, double num2, double expected)
        {
            var result = _basicMaths.Divide(num1, num2);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(int.MaxValue, 1, (double)int.MaxValue)]  // BVA: max / 1
        [InlineData(int.MinValue, 1, (double)int.MinValue)]  // BVA: min / 1
        public void Divide_BVA_ShouldHandleEdgeCases(double num1, double num2, double expected)
        {
            var result = _basicMaths.Divide(num1, num2);
            Assert.Equal(expected, result);
        }

        [Fact]
        public void Divide_ByZero_ShouldThrowDivideByZeroException()
        {
            var exception = Assert.Throws<DivideByZeroException>(() => _basicMaths.Divide(10, 0));
            Assert.Equal("Division by zero is not allowed.", exception.Message);
        }
    }
}