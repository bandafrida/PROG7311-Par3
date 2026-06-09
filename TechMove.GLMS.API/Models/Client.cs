using System.ComponentModel.DataAnnotations;

namespace TechMove.GLMS.API.Models
{
    public class Client
    {
        public int ClientId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string ContactDetails { get; set; }

        [Required]
        public string Region { get; set; }

        // Navigation Property
        public List<Contract>? Contracts { get; set; }
    }
}