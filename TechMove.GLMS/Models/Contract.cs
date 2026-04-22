namespace TechMove.GLMS.Models
{
    public class Contract
    {
        public int ContractId { get; set; }
        public int ClientId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public string AgreementFilePath { get; set; }
        public Client Client { get; set; }
        public List<ServiceRequest> ServiceRequests { get; set; }
    }
}
