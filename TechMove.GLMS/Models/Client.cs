namespace TechMove.GLMS.Models
{
    public class Client
    {
        public int ClientId { get; set; }
        public string Name { get; set; }
        public string ContactDetails { get; set; }
        public string Region { get; set; }
        public List<Contract> Contracts { get; set; }
    }
}
