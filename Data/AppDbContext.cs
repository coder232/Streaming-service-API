using KochetovStreaming.Data;
using Microsoft.EntityFrameworkCore;
using KochetovStreaming.Models;
namespace KochetovStreaming.Data

{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Users => Set<User>();
        public DbSet<Subscription> Subscriptions => Set<Subscription>();
        public DbSet<Track> Tracks => Set<Track>();
        public DbSet<Album> Albums => Set<Album>();
        public DbSet<Genre> Genres => Set<Genre>();
        public DbSet<Musician> Musicians => Set<Musician>();
        public DbSet<Band> Bands => Set<Band>();
        public DbSet<Playlist> Playlists => Set<Playlist>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(e => {
                e.HasKey(u => u.Username);
                e.HasIndex(u => u.Email).IsUnique();

                e.HasOne(u => u.Subscription).WithMany(s => s.Users).HasForeignKey(u => u.SubscriptionId).OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Playlist>()
                .HasOne(p => p.User).WithMany(u => u.Playlists)
                .HasForeignKey(p => p.Username);
            modelBuilder.Entity<Subscription>().Property(s => s.Cost).HasPrecision(18, 2);
            modelBuilder.Entity<Track>(e =>{
                e.Property(t => t.Duration).HasColumnType("time");
                e.HasOne(t => t.Genre).WithMany(s => s.Tracks).HasForeignKey(t => t.GenreId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(t => t.Album).WithMany(a => a.Tracks).HasForeignKey(t => t.AlbumId);
            });

            modelBuilder.Entity<Musician>().Property(m => m.Name).HasMaxLength(60);
            modelBuilder.Entity<Genre>().Property(g => g.Name).HasMaxLength(40);
        }
    }
}
