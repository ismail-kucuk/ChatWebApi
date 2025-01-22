namespace ChatWebApi.Models.Spotify
{
    public class profiles
    {
        public string id { get; set; }
        public string email { get; set; }
    }
    public class artist
    {
        public artistname[] artists {  get; set; }
    }
    public class artistname
    {
        public string name { get; set; }
        
    }

    
    public class musicname
    {
        public string name { get; set; }

    }
    public class music
    {
        public string musicname { get; set; }
        public string artists { get; set; }
        public string artists1 { get; set; }
        public string artists2 { get; set; }
        public string artists3 { get; set; }
        public string artists4 { get; set; }

    }
    public class tknid
    {
        public int id { get; set; }
    }

}
