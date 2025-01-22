// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.SignalR;
// using MyWebApiProject.Data;
// using System.Threading.Tasks;

// [Route("api/[controller]")]
// [ApiController]
// public class ChatController : ControllerBase
// { 
//     private readonly IHubContext<ChatHub> _hubContext;
//     private readonly ApplicationDbContext _context;

//     public ChatController(IHubContext<ChatHub> hubContext, ApplicationDbContext context)
//     {
//         _hubContext = hubContext;
//         _context = context;
//     }


// [HttpPost("send-message")]
// public async Task<IActionResult> SendMessage([FromBody] MessageDto message)
// {
//     if (message == null)
//     {
//         return BadRequest(new { error = "Mesaj bilgileri eksik." });
//     }

//     // Mesajı veritabanına kaydet
//     var chatMessage = new Message
//     {
//         User = message.User,
//         Content = message.Message,  // MessageDto'dan gelen mesaj içeriği
//         RoomName = message.Room,    // Room bilgisi
//         SenderId = message.SenderId,
//         ReceiverId = message.ReceiverId,
//         Timestamp = DateTime.UtcNow
//     };

//     _context.Messages.Add(chatMessage);
//     await _context.SaveChangesAsync();

//     // Mesajı ilgili SignalR grubuna ilet
//     await _hubContext.Clients.Group(message.Room).SendAsync("ReceiveMessage", new
//     {
//         user = message.User,
//         content = message.Message,
//         roomName = message.Room,
//         timestamp = chatMessage.Timestamp
//     });

//     return Ok(new { status = "Mesaj gönderildi", room = message.Room });
// }  
// }

// public class MessageDto
// {
//     public required string User { get; set; }
//     public required string Message { get; set; }
//     public required string Room { get; set; }
//     public required string SenderId { get; set; }  // Yeni eklenen alan
//     public required string ReceiverId { get; set; }  // Yeni eklenen alan

// }