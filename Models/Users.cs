using System.ComponentModel.DataAnnotations;

namespace MyWebApiProject.Models
{


    public class UserModel
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public required string Email { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Kullanıcının oluşturulma tarihi
                                                                   //public string RefreshToken { get; set; } = "asdfasdfasdfasfsafsafasdfasfasf"; // Varsayılan olarak boş bir string
                                                                   //public DateTime? RefreshTokenExpiryDate { get; set; } = DateTime.UtcNow;


    }
}
