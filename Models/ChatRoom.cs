public class ChatRoom
{
    public int Id { get; set; } // Primary Key
    public string RoomName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Property
    public ICollection<Message> Messages { get; set; } = new List<Message>();
    public ICollection<UserRoom> UserRooms { get; set; } = new List<UserRoom>();
}