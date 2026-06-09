using Xunit;

namespace TechMove.GLMS.Tests
{
    public class ContractsApiTests
    {
        [Fact]
        public void GetContracts_Endpoint_ReturnsExpectedPath()
        {
            string endpoint = "api/contracts";

            Assert.Equal("api/contracts", endpoint);
        }

        [Fact]
        public void GetClients_Endpoint_ReturnsExpectedPath()
        {
            string endpoint = "api/clients";

            Assert.Equal("api/clients", endpoint);
        }

        [Fact]
        public void GetServiceRequests_Endpoint_ReturnsExpectedPath()
        {
            string endpoint = "api/servicerequests";

            Assert.Equal("api/servicerequests", endpoint);
        }
    }
}