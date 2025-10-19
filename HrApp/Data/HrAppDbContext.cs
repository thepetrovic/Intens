using Models;
using Microsoft.EntityFrameworkCore;

namespace Data;

public class HrAppDbContext : DbContext
{
    public HrAppDbContext(DbContextOptions<HrAppDbContext> options)
        : base(options) { }

    public DbSet<Candidate> Candidates { get; set; }
    public DbSet<Skill> Skills { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Candidate>()
            .HasMany(c => c.Skills)
            .WithMany(s => s.Candidates)
            .UsingEntity(j => j.ToTable("CandidateSkills"));
    }
}
