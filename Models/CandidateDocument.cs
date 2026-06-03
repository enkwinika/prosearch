using System;
using System.ComponentModel.DataAnnotations;

namespace CareerHub.Models
{
    public class CandidateDocument
    {
        public int Id { get; set; }
        
        public int CandidateId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string DocumentName { get; set; } // Friendly name like "Honours Degree"
        
        [Required]
        public string DocumentType { get; set; } // e.g. "CV", "Certificate", "ID", "Portfolio"
        
        [Required]
        public string FilePath { get; set; }
        
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
