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
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserRoom>()
                .HasKey(ur => new { ur.UserId, ur.RoomId }); // Birincil anahtar olarak UserId ve RoomId'yi belirle
        }
        public required DbSet<ChatRoom> ChatRooms { get; set; }
        public required DbSet<UserRoom> UserRooms { get; set; }
        public required DbSet<Message> Messages { get; set; }
        public required DbSet<UserModel> Users { get; set; }
    }
}
