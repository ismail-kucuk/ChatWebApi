using MyWebApiProject.Models;
using System.ComponentModel.DataAnnotations;

namespace ChatWebApi.Models.Spotify
{
    public class TokenModels
    {
        [Key]
        public int Id { get; set; } // primary key
        public string refresh_token { get; set; }
        public string access_token { get; set; }
        public string token_type { get; set; }
        public string scope { get; set; }
        public string expires_in { get; set; }
        public string code { get; set; }
    }
}
