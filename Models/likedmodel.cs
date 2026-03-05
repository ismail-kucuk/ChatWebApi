using System.ComponentModel.DataAnnotations;

public class Like
{
    [Key]
    public int Id { get; set; }  // Beğeni kaydının benzersiz ID'si

    [Required]
    public int UserId { get; set; } // Beğeniyi yapan kişi

    [Required]
    public int LikedUserId { get; set; } // Beğenilen kişi

    public bool IsLiked { get; set; } = false; // Beğeni durumu

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Beğeni tarihi
}