using Xunit;

namespace TechMove.GLMS.Tests
{
    public class CurrencyTests
    {
        [Fact]
        public void ConvertUsdToZar_GivenSpecificRate_ReturnsCorrectAmount()
        {
            // Arrange
            decimal usdAmount = 100;
            decimal exchangeRate = 18.50m;

            // Act
            decimal zarAmount = usdAmount * exchangeRate;

            // Assert
            Assert.Equal(1850, zarAmount);
        }
    }
}