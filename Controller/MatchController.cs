using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebApiProject.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ChatWebApi.Controllers.Match
{
    [ApiController]
    [Route("api/match")]
    public class MatchController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MatchController(ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task<bool> IsMutualLike(int userId, int likedUserId)
        {
            return await _context.Likes.AnyAsync(l => l.UserId == likedUserId && l.LikedUserId == userId);
        }

        private async Task<bool> IsAlreadyLiked(int userId, int likedUserId)
        {
            return await _context.Likes.AnyAsync(l => l.UserId == userId && l.LikedUserId == likedUserId);
        }

        [HttpPost("confirm-match")]
        public async Task<IActionResult> ConfirmMatch([FromBody] Like model)
        {
            if (!await IsMutualLike(model.UserId, model.LikedUserId))
                return BadRequest(new { message = "Bu kullanıcı sizi beğenmemiş!" });

            var existingLike = await _context.Likes
                .FirstOrDefaultAsync(l => l.UserId == model.UserId && l.LikedUserId == model.LikedUserId);


            _context.Likes.Add(new Like
            {
                UserId = model.UserId,
                LikedUserId = model.LikedUserId,
                IsLiked = true,
                CreatedAt = DateTime.UtcNow
            });


            await _context.SaveChangesAsync();
            return Ok(new { message = "Eşleşme tamamlandı!" });
        }
        [HttpPost("like")]
        public async Task<IActionResult> LikeUser([FromBody] Like model)
        {
            if (model.UserId == model.LikedUserId)
                return BadRequest(new { message = "Kullanıcı kendisini beğenemez!" });

            if (await IsAlreadyLiked(model.UserId, model.LikedUserId))
                return BadRequest(new { message = "Bu kullanıcıyı zaten beğendiniz." });

            _context.Likes.Add(new Like { UserId = model.UserId, LikedUserId = model.LikedUserId, CreatedAt = DateTime.UtcNow });
            await _context.SaveChangesAsync();

            return Ok(new { message = "Kullanıcı beğenildi." });
        }

        private async Task<IActionResult> GetLikedUsersBase(int userId, bool isLikedBy)
        {
            var likedUsers = await _context.Likes
                .Where(l => isLikedBy ? l.LikedUserId == userId : l.UserId == userId)
                .Select(l => isLikedBy ? l.UserId : l.LikedUserId)
                .Join(_context.Users, l => l, u => u.Id, (l, u) => new { u.Id, u.Username })
                .ToListAsync();

            return Ok(likedUsers);
        }

        [HttpGet("likedBy/{userId}")]
        public async Task<IActionResult> GetLikedByUsers(int userId) => await GetLikedUsersBase(userId, true);

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetLikedUsers(int userId) => await GetLikedUsersBase(userId, false);

        [HttpGet("isMatch/{likedUserId}")]
        public async Task<IActionResult> CheckMatch(int likedUserId)
        {
            return Ok(new { match = await _context.Likes.AnyAsync(l => l.UserId == likedUserId) });
        }
        [HttpGet("matches/{userId}")]
        public async Task<IActionResult> GetMatches(int userId)
        {
            var matches = await _context.Likes
                .Where(l => _context.Likes
                    .Any(m => m.UserId == l.LikedUserId && m.LikedUserId == l.UserId) && l.UserId == userId)
                .Select(l => l.LikedUserId)
                .Distinct()
                .Join(_context.Users, id => id, user => user.Id, (id, user) => new
                {
                    user.Id,
                    user.Username
                })
                .ToListAsync();

            return Ok(matches);
        }
    }
}
