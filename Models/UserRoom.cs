using MyWebApiProject.Models;

public class UserRoom
{
    public int UserId { get; set; } // Foreign Key
    public int RoomId { get; set; } // Foreign Key
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public UsersModels User { get; set; }
    public ChatRoom Room { get; set; }
}