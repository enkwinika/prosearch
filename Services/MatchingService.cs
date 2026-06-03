using System;
using System.Linq;
using CareerHub.Models;

namespace CareerHub.Services
{
    public interface IMatchingService
    {
        int CalculateMatchScore(Candidate candidate, SearchRequest request);
    }

    public class MatchingService : IMatchingService
    {
        public int CalculateMatchScore(Candidate candidate, SearchRequest request)
        {
            double totalScore = 0;

            // 1. Skills Match (40%)
            var reqSkills = request.RequiredSkills ?? new System.Collections.Generic.List<string>();
            if (reqSkills.Any())
            {
                var candidateSkills = candidate.SkillList;
                var matchedSkills = candidateSkills.Intersect(reqSkills, StringComparer.OrdinalIgnoreCase).Count();
                double skillScore = (double)matchedSkills / reqSkills.Count * 40;
                totalScore += skillScore;
            }
            else
            {
                totalScore += 40; // If no skills required, full score
            }

            // 2. Experience (20%)
            if (candidate.ExperienceYears >= request.MinExperienceYears)
            {
                totalScore += 20;
            }
            else if (candidate.ExperienceYears > 0 && request.MinExperienceYears > 0)
            {
                totalScore += (double)candidate.ExperienceYears / request.MinExperienceYears * 20;
            }

            // 3. Salary Fit (15%)
            if (request.MaxSalary > 0)
            {
                if (candidate.SalaryExpectationMax <= request.MaxSalary)
                {
                    totalScore += 15;
                }
                else if (candidate.SalaryExpectationMin <= request.MaxSalary)
                {
                    totalScore += 7.5;
                }
            }
            else
            {
                totalScore += 15;
            }

            // 4. Availability (15%)
            if (request.PreferredAvailability.HasValue)
            {
                if (candidate.Availability == request.PreferredAvailability)
                {
                    totalScore += 15;
                }
                else if (candidate.Availability == AvailabilityStatus.AvailableNow)
                {
                    totalScore += 10;
                }
            }
            else
            {
                totalScore += 15;
            }

            // 5. Location/Remote (10%)
            if (request.RemoteOnly)
            {
                totalScore += 10; 
            }
            else if (!string.IsNullOrEmpty(request.PreferredLocation) && !string.IsNullOrEmpty(candidate.Location))
            {
                if (candidate.Location.IndexOf(request.PreferredLocation, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    totalScore += 10;
                }
            }
            else
            {
                totalScore += 10;
            }

            return (int)Math.Min(100, Math.Round(totalScore));
        }
    }
}
