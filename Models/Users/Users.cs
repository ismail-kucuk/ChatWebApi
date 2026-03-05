using System.ComponentModel.DataAnnotations;

namespace MyWebApiProject.Models
{
    public class UsersModels
    {
        public int Id { get; set; } // Primary Key
        public string Username { get; set; }
        public string Email { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Property
        public ICollection<Message> Messages { get; set; } = new List<Message>();
        public ICollection<UserRoom> UserRooms { get; set; } = new List<UserRoom>();
    }
}
