namespace TechMove.GLMS.API.Models
{
    public class ServiceRequest
    {
        public int ServiceRequestId { get; set; }
        public int ContractId { get; set; }
        public string Description { get; set; }
        public double Cost { get; set; } //USD
        public double LocalCost { get; set; } //ZAR
        public string Status { get; set; }
        public Contract Contract { get; set; }
    }
}
