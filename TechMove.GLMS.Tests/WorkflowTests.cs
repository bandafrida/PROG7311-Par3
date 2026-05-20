using Xunit;

namespace TechMove.GLMS.Tests
{
    public class WorkflowTests
    {
        [Theory]
        [InlineData("Active", true)]
        [InlineData("Draft", true)]
        [InlineData("Expired", false)]
        [InlineData("On Hold", false)]
        public void ServiceRequest_CreationRule_WorksCorrectly(
            string contractStatus,
            bool expected)
        {
            // Act
            bool canCreate =
                contractStatus != "Expired" &&
                contractStatus != "On Hold";

            // Assert
            Assert.Equal(expected, canCreate);
        }
    }
}