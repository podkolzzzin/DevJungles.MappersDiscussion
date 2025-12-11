using DevJungles.MappersDiscussion.Infrastructure.Db.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevJungles.MappersDiscussion.Infrastructure.Db;

public class SumoDbContext : DbContext
{
    public SumoDbContext(DbContextOptions<SumoDbContext> options) : base(options) { }

    public DbSet<WrestlerEntity> Wrestlers => Set<WrestlerEntity>();
    public DbSet<TournamentEntity> Tournaments => Set<TournamentEntity>();
    public DbSet<BoutEntity> Bouts => Set<BoutEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WrestlerEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Shikona).IsRequired();
            e.HasIndex(x => x.Shikona).IsUnique();
        });

        modelBuilder.Entity<TournamentEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired();
        });

        modelBuilder.Entity<BoutEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Tournament)
                .WithMany(t => t.Bouts)
                .HasForeignKey(x => x.TournamentId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.EastWrestler)
                .WithMany(w => w.EastBouts)
                .HasForeignKey(x => x.EastWrestlerId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.WestWrestler)
                .WithMany(w => w.WestBouts)
                .HasForeignKey(x => x.WestWrestlerId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Winner)
                .WithMany()
                .HasForeignKey(x => x.WinnerId)
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}
