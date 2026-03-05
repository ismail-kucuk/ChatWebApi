public class ChatRoom
{
    public int Id { get; set; }
    public string RoomName { get; set; }

    // Navigation Property
    public ICollection<Message> Messages { get; set; } = new List<Message>();
    public ICollection<UserRoom> UserRooms { get; set; } = new List<UserRoom>();
}