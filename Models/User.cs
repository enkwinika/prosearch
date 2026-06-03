using System;
using System.ComponentModel.DataAnnotations;

namespace CareerHub.Models
{
    public enum UserRole
    {
        Admin,
        Candidate,
        Company
    }

    public class User
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public UserRole Role { get; set; }

        public bool IsApproved { get; set; } = true;
        public bool IsBlocked { get; set; } = false;

        [MaxLength(20)]
        public string ContactNumber { get; set; }

        public bool IsEmailConfirmed { get; set; } = false;

        public string ActivationToken { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
