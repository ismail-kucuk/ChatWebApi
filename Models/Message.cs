public class Message
{
    public int Id { get; set; } // Primary Key
    public string Content { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    // Foreign Keys
    public int UserId { get; set; }
    public int RoomId { get; set; }

    // Navigation Properties
    public int chatRoomId { get; set; }
}