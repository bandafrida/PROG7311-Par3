using System.ComponentModel.DataAnnotations;

namespace TechMove.GLMS.API.Models
{
    public class Contract
    {
        public int ContractId { get; set; }

        // FOREIGN KEY
        [Required]
        public int ClientId { get; set; }

        // NAVIGATION PROPERTY
        public Client? Client { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public string Status { get; set; }

        public string? AgreementFilePath { get; set; }
    }
}