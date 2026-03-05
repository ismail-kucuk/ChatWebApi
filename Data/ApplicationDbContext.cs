using ChatWebApi.Models.Spotify;
using ChatWebApi.Models.Users;
using Microsoft.EntityFrameworkCore;
using MyWebApiProject.Models;
namespace MyWebApiProject.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=31.57.156.116,44430;Database=Users;User Id=ismail;Password=123qweASD.;TrustServerCertificate=true;");
            }
        }
        public DbSet<Like> Likes { get; set; }
        public required DbSet<ChatRoom> ChatRooms { get; set; }
        public required DbSet<UserRoom> UserRooms { get; set; }
        public required DbSet<Message> Messages { get; set; }
        public required DbSet<UsersModels> Users { get; set; }
        public required DbSet<TokenModels> SpotifyTokens { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserRoom>()
                .HasKey(ur => new { ur.UserId, ur.RoomId, ur.JoinedAt });

            // ... other entity configurations ...
        }
    }
}
