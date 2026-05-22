using Xunit;
using BankAccountApp;

namespace BankAccountTests
{
    public class BankAccountTests
    {
        // ==================== DEBIT TESTS ====================

        [Theory]
        [InlineData("Trung Pham", 1000, 200, 800)]   // EP: valid debit
        [InlineData("Ky Pham", 500, 100, 400)]        // EP: valid debit
        [InlineData("Thai Pham", 300, 50, 250)]       // EP: valid debit
        [InlineData("User", 1000, 1000, 0)]           // BVA: debit all balance
        public void Debit_WithValidAmount_ShouldUpdateBalance(
            string customerName, decimal initialBalance, decimal debitAmount, decimal expectedBalance)
        {
            // Arrange
            var account = new BankAccount(customerName, initialBalance);

            // Act
            account.Debit(debitAmount);

            // Assert
            Assert.Equal(expectedBalance, account.Balance);
        }

        [Theory]
        [InlineData("Ky Trung Pham", 100, 150)]   // EP: insufficient funds
        [InlineData("User", 50, 51)]               // BVA: just over balance
        [InlineData("User", 0, 1)]                 // BVA: zero balance
        public void Debit_WithInsufficientFunds_ShouldThrowException(
            string customerName, decimal initialBalance, decimal debitAmount)
        {
            // Arrange
            var account = new BankAccount(customerName, initialBalance);

            // Act & Assert
            var exception = Assert.Throws<InvalidOperationException>(() => account.Debit(debitAmount));
            Assert.Equal("Insufficient funds", exception.Message);
        }

        // ==================== CREDIT TESTS ====================

        [Theory]
        [InlineData("Trung Pham", 1000, 500, 1500)]   // EP: credit to existing balance
        [InlineData("Ky Pham", 0, 100, 100)]           // EP: credit to zero balance
        [InlineData("Thai Pham", 300, 0, 300)]         // BVA: credit zero
        [InlineData("User", 0, 0, 0)]                  // BVA: all zero
        public void Credit_ShouldIncreaseBalance(
            string customerName, decimal initialBalance, decimal creditAmount, decimal expectedBalance)
        {
            // Arrange
            var account = new BankAccount(customerName, initialBalance);

            // Act
            account.Credit(creditAmount);

            // Assert
            Assert.Equal(expectedBalance, account.Balance);
        }

        // ==================== WITHDRAW TESTS ====================

        [Theory]
        [InlineData("Trung Pham", 1000, 200, 800)]   // EP: valid withdraw
        [InlineData("Ky Pham", 500, 100, 400)]        // EP: valid withdraw
        [InlineData("User", 1000, 1000, 0)]           // BVA: withdraw all
        public void Withdraw_WithValidAmount_ShouldDecreaseBalance(
            string customerName, decimal initialBalance, decimal withdrawAmount, decimal expectedBalance)
        {
            // Arrange
            var account = new BankAccount(customerName, initialBalance);

            // Act
            account.Withdraw(withdrawAmount);

            // Assert
            Assert.Equal(expectedBalance, account.Balance);
        }

        [Theory]
        [InlineData("Ky Trung Pham", 100, 150)]   // EP: insufficient funds
        [InlineData("User", 50, 51)]               // BVA: just over balance
        public void Withdraw_WithInsufficientFunds_ShouldThrowException(
            string customerName, decimal initialBalance, decimal withdrawAmount)
        {
            // Arrange
            var account = new BankAccount(customerName, initialBalance);

            // Act & Assert
            var exception = Assert.Throws<InvalidOperationException>(() => account.Withdraw(withdrawAmount));
            Assert.Equal("Insufficient funds", exception.Message);
        }

        // ==================== PROPERTIES TESTS ====================

        [Fact]
        public void CustomerName_ShouldBeSetCorrectly()
        {
            var account = new BankAccount("Trung Pham", 1000);
            Assert.Equal("Trung Pham", account.CustomerName);
        }

        [Fact]
        public void InitialBalance_ShouldBeSetCorrectly()
        {
            var account = new BankAccount("Ky Pham", 500);
            Assert.Equal(500, account.Balance);
        }
    }
}