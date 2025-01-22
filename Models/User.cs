public class User
{
    public int Id { get; set; } // Primary Key
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Property
    public ICollection<Message> Messages { get; set; } = new List<Message>();
    public ICollection<UserRoom> UserRooms { get; set; } = new List<UserRoom>();
}