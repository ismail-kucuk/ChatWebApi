namespace ChatWebApi.Models.Spotify
{
    public class tokn
    {
        public string refresh_token { get; set; }
        public string access_token { get; set; }
        public List<TokenModelss> tokens { get; set; }
    }
    public class TokenModelss
    {
        public string refresh_token { get; set; }
        public string access_token { get; set; }
        public string token_type { get; set; }
        public string scope { get; set; }
        public string expires_in { get; set; }
        public string code { get; set; }
    }
}
