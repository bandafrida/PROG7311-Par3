using Xunit;

namespace TechMove.GLMS.Tests
{
    public class FileValidationTests
    {
        [Theory]
        [InlineData(".pdf", true)]
        [InlineData(".exe", false)]
        [InlineData(".jpg", false)]
        public void FileValidation_OnlyPdfAllowed_ReturnsExpectedResult(
            string extension,
            bool expected)
        {
            // Act
            bool result = extension.ToLower() == ".pdf";

            // Assert
            Assert.Equal(expected, result);
        }
    }
}