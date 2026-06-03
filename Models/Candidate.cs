using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace CareerHub.Models
{
    public enum AvailabilityStatus
    {
        AvailableNow,
        NoticePeriod,
        NotAvailable
    }

    public class Candidate
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [MaxLength(20)]
        public string ContactNumber { get; set; }

        public string Location { get; set; }

        public string Industry { get; set; }

        public int ExperienceYears { get; set; }

        public string Education { get; set; }

        public decimal SalaryExpectationMin { get; set; }
        public decimal SalaryExpectationMax { get; set; }

        public AvailabilityStatus Availability { get; set; }

        public string Skills { get; set; }

        public string CVPath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public int ProfileViews { get; set; } = 0;
        public bool IsVisible { get; set; } = true;

        public string WorkExperience { get; set; }
        
        public string NoticePeriod { get; set; }
        public string WillingToRelocate { get; set; }
        public string PreferredWorkType { get; set; }
        public string References { get; set; }

        [NotMapped]
        public List<string> SkillList => string.IsNullOrEmpty(Skills) ? new List<string>() : Skills.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();

        [NotMapped]
        public List<SkillEntry> SkillListRich
        {
            get
            {
                if (string.IsNullOrEmpty(Skills)) return new List<SkillEntry>();
                try
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<List<SkillEntry>>(Skills) ?? new List<SkillEntry>();
                }
                catch
                {
                    // Fallback for comma-separated skills
                    var list = new List<SkillEntry>();
                    foreach (var item in Skills.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        list.Add(new SkillEntry { SkillName = item.Trim(), Level = "Intermediate", Years = "1" });
                    }
                    return list;
                }
            }
        }

        [NotMapped]
        public List<string> EducationList => string.IsNullOrEmpty(Education) ? new List<string>() : Education.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();

        [NotMapped]
        public List<QualificationEntry> QualificationList
        {
            get
            {
                if (string.IsNullOrEmpty(Education)) return new List<QualificationEntry>();
                try
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<List<QualificationEntry>>(Education) ?? new List<QualificationEntry>();
                }
                catch
                {
                    // Fallback to comma-separated list
                    var fallbackList = new List<QualificationEntry>();
                    foreach (var item in Education.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        fallbackList.Add(new QualificationEntry { Degree = item.Trim(), Institution = "Not specified", Year = "N/A" });
                    }
                    return fallbackList;
                }
            }
        }

        [NotMapped]
        public List<WorkExperienceEntry> WorkExperienceList
        {
            get
            {
                if (string.IsNullOrEmpty(WorkExperience)) return new List<WorkExperienceEntry>();
                try
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<List<WorkExperienceEntry>>(WorkExperience) ?? new List<WorkExperienceEntry>();
                }
                catch
                {
                    return new List<WorkExperienceEntry>();
                }
            }
        }

        [NotMapped]
        public List<ReferenceEntry> ReferenceList
        {
            get
            {
                if (string.IsNullOrEmpty(References)) return new List<ReferenceEntry>();
                try
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<List<ReferenceEntry>>(References) ?? new List<ReferenceEntry>();
                }
                catch
                {
                    return new List<ReferenceEntry>();
                }
            }
        }
    }

    public class SkillEntry
    {
        public string SkillName { get; set; }
        public string Level { get; set; }
        public string Years { get; set; }
    }

    public class QualificationEntry
    {
        public string Degree { get; set; }
        public string Institution { get; set; }
        public string Year { get; set; }
    }

    public class WorkExperienceEntry
    {
        public string Role { get; set; }
        public string Company { get; set; }
        public string Start { get; set; }
        public string End { get; set; }
        public string Description { get; set; }
    }

    public class ReferenceEntry
    {
        public string Name { get; set; }
        public string Company { get; set; }
        public string Role { get; set; }
        public string Contact { get; set; }
    }
}
