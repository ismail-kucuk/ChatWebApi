using Microsoft.AspNetCore.SignalR;
using MyWebApiProject.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using MyWebApiProject.Models;
using MyWebApiProject.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;

public class ChatHub : Hub
{
    UserRoom userRoom;
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public ChatHub(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    // Odaya katılma metodu
    public async Task JoinRoom(string roomName)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, roomName);
        await Clients.Caller.SendAsync("ReceiveMessage", "System", $"You have joined the room {roomName}");
    }

    // Odaya mesaj gönderme metodu
    public async Task SendMessage(string roomName, string message, int senderId, int receiverId)
    {
        // Oda var mı kontrol et
        var chatRoom = await _context.ChatRooms.FirstOrDefaultAsync(r => r.RoomName == roomName);
        if (chatRoom == null)
        {
            // Oda yoksa oluştur
            chatRoom = new ChatRoom
            {
                RoomName = roomName
            };
            _context.ChatRooms.Add(chatRoom);
            await _context.SaveChangesAsync();
        }

        // Gönderenin odaya katılımını kontrol et
        var senderRoom = await _context.UserRooms
            .FirstOrDefaultAsync(ur => ur.UserId == senderId && ur.RoomId == chatRoom.Id);

        if (senderRoom == null)
        {
            senderRoom = new UserRoom
            {
                UserId = senderId,
                RoomId = chatRoom.Id,
                JoinedAt = DateTime.UtcNow
            };
            _context.UserRooms.Add(senderRoom);
        }

        // Alıcının odaya katılımını kontrol et
        var receiverRoom = await _context.UserRooms
            .FirstOrDefaultAsync(ur => ur.UserId == receiverId && ur.RoomId == chatRoom.Id);

        if (receiverRoom == null)
        {
            receiverRoom = new UserRoom
            {
                UserId = receiverId,
                RoomId = chatRoom.Id,
                JoinedAt = DateTime.UtcNow
            };
            _context.UserRooms.Add(receiverRoom);
        }

        await _context.SaveChangesAsync();

        // Mesajı kaydet
        var newMessage = new Message
        {
            Content = message,
            SentAt = DateTime.UtcNow,
            UserId = senderId,
            RoomId = chatRoom.Id,
            IsRead = false // Mesaj ilk başta okunmamış olmalı
        };
        _context.Messages.Add(newMessage);
        await _context.SaveChangesAsync();

        // SignalR grubuna mesaj gönder
        await Clients.Group(roomName).SendAsync("ReceiveMessage", senderId, message);
    }
    // Kullanıcı odaya katıldığında en son mesajı al
    public async Task GetRoomMessages(string roomName)
    {
        var connectionString = "Server=31.57.156.116,1433;Database=Users;User Id=ismail;Password=123qweASD..;TrustServerCertificate=true;";

        using (var connection = new SqlConnection(connectionString))
        {
            await connection.OpenAsync();

            // RoomId'ye göre mesajları çekme
            var query = "SELECT * FROM Messages WHERE RoomId = @roomName ORDER BY SentAt DESC";

            using (var command = new SqlCommand(query, connection))
            {
                // Parametreyi ekleyin
                command.Parameters.AddWithValue("@roomName", roomName);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    // Veritabanından gelen mesajları gönderme
                    while (await reader.ReadAsync())
                    {
                        var messageId = reader["Id"];
                        var messageContent = reader["Content"];
                        var roomId = reader["RoomId"];
                        var sentAt = reader["SentAt"];
                        var userIdFromDb = reader["UserId"];
                        var Isread = reader["IsRead"];

                        // Mesajı kullanıcıya gönderme
                        await Clients.Caller.SendAsync("ReceiveMessage", userIdFromDb.ToString(), messageContent, Isread);
                    }
                }
            }
        }
    }
    public async Task GetLastMessages(string userId)
    {
        // Veritabanı bağlantı ve sorgu işlemleri
        var connectionString = "Server=31.57.156.116,1433;Database=Users;User Id=ismail;Password=123qweASD..;TrustServerCertificate=true;";

        using (var connection = new Microsoft.Data.SqlClient.SqlConnection(connectionString))
        {
            await connection.OpenAsync();

            var query = "exec GetLatestMessages @UserId";

            using (var command = new Microsoft.Data.SqlClient.SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var roomId = reader["RoomId"];
                        var roomName = reader["UserId"];
                        var content = reader["Content"];
                        var sentAt = reader["SentAt"];
                        var userName = reader["Username"];
                        var Isread = reader["IsRead"];

                        await Clients.Caller.SendAsync("ReceiveMessages", roomId, roomName, content, sentAt, userName, Isread);
                    }
                }
            }
        }
    }
}