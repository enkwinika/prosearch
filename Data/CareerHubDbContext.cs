using System.Data.Entity;
using CareerHub.Models;

namespace CareerHub.Data
{
    public class CareerHubDbContext : DbContext
    {
        public CareerHubDbContext()
            : base("name=DefaultConnection")
        {
            Database.SetInitializer<CareerHubDbContext>(null);
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Invitation> Invitations { get; set; }
        public DbSet<CandidateDocument> CandidateDocuments { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // No cascade deletes to avoid SQL Server cycle errors
            modelBuilder.Conventions.Remove<System.Data.Entity.ModelConfiguration.Conventions.OneToManyCascadeDeleteConvention>();
        }
    }
}
