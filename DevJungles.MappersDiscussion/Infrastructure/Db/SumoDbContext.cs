using DevJungles.MappersDiscussion.Infrastructure.Db.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevJungles.MappersDiscussion.Infrastructure.Db;

public class SumoDbContext : DbContext
{
    public SumoDbContext(DbContextOptions<SumoDbContext> options) : base(options) { }

    public DbSet<WrestlerEntity> Wrestlers => Set<WrestlerEntity>();
    public DbSet<TournamentEntity> Tournaments => Set<TournamentEntity>();
    public DbSet<BoutEntity> Bouts => Set<BoutEntity>();
    public DbSet<PromotionEntity> Promotions => Set<PromotionEntity>();
    public DbSet<StableEntity> Stables => Set<StableEntity>();
    public DbSet<BanzukeEntity> Banzukes => Set<BanzukeEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WrestlerEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Shikona).IsRequired();
            e.HasIndex(x => x.Shikona).IsUnique();

            e.HasOne(x => x.Mentor)
                .WithMany(x => x.Proteges)
                .HasForeignKey(x => x.MentorId)
                .OnDelete(DeleteBehavior.Restrict);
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

        modelBuilder.Entity<PromotionEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired();
            e.HasMany(x => x.Tournaments)
                .WithOne()
                .HasForeignKey("PromotionId")
                .OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Wrestlers)
                .WithOne()
                .HasForeignKey("PromotionId")
                .OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Stables)
                .WithOne(x => x.Promotion)
                .HasForeignKey(x => x.PromotionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StableEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired();
            e.HasMany(x => x.Wrestlers)
                .WithOne()
                .HasForeignKey("StableId")
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Promotion)
                .WithMany(x => x.Stables)
                .HasForeignKey(x => x.PromotionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BanzukeEntity>(e =>
        {
            e.HasKey(x => new { x.TournamentId, x.WrestlerId });
            e.HasOne(x => x.Tournament)
                .WithMany()
                .HasForeignKey(x => x.TournamentId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Wrestler)
                .WithMany()
                .HasForeignKey(x => x.WrestlerId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
