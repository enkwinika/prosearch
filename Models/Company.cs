using System;
using System.ComponentModel.DataAnnotations;

namespace CareerHub.Models
{
    public class Company
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        public string ContactPerson { get; set; }

        public string Industry { get; set; }

        public string Location { get; set; }

        public bool IsVerified { get; set; }
        public DateTime? SubscriptionExpiry { get; set; }
        public string SubscriptionStatus { get; set; } = "Active"; // Default to Active for now
        public string ContactEmail { get; set; }

        public string Website { get; set; }

        public string Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
