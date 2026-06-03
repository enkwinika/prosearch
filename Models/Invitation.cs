using System;
using System.ComponentModel.DataAnnotations;

namespace CareerHub.Models
{
    public enum InvitationStatus
    {
        Pending,
        Accepted,
        Declined,
        CounterOffer
    }

    public class Invitation
    {
        public int Id { get; set; }

        public int CompanyId { get; set; }

        public int CandidateId { get; set; }

        [Required]
        public string Message { get; set; }

        public decimal SalaryOffer { get; set; }

        public string JobDescriptionLink { get; set; }

        public InvitationStatus Status { get; set; } = InvitationStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? RespondedAt { get; set; }
    }
}
