using MyWebApiProject.Models;

public class Message
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public int UserId { get; set; }
    public string Content { get; set; }
    public DateTime SentAt { get; set; }
    public bool IsRead { get; set; } = false; // Varsayılan olarak okunmamış


    // Navigation Property
    public UsersModels User { get; set; }
    public ChatRoom Room { get; set; }
}