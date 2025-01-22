public class UserRoom
{
    public int Id { get; set; } // Primary Key

    public int UserId { get; set; } // Foreign Key
    public User User { get; set; } = null!;

    public int RoomId { get; set; } // Foreign Key
    public ChatRoom Room { get; set; } = null!;

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}