using System.Collections.Generic;

namespace CareerHub.Models
{
    public class SearchRequest
    {
        public List<string> RequiredSkills { get; set; } = new List<string>();
        public int MinExperienceYears { get; set; }
        public decimal MaxSalary { get; set; }
        public string PreferredLocation { get; set; }
        public bool RemoteOnly { get; set; }
        public AvailabilityStatus? PreferredAvailability { get; set; }
    }
}
