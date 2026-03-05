using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Data;
using System.Net;
using System.Text;
using Microsoft.AspNetCore.SignalR;
using ChatWebApi.Models.Spotify;
using ChatWebApi.Models.Token;
using System.Net.Http.Headers;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Authorization;
namespace ChatWebApi.Controllers.Spotify
{
    [ApiController]
    [Route("api/{action}")]
    public class SpotifyController(IConfiguration configuration) : ControllerBase
    {
        TokenModels Token = new TokenModels();
        profiles profil = new profiles();

        private readonly IConfiguration _configuration = configuration;

        [HttpGet]
        public RedirectResult Authorize()
        {
            return new RedirectResult(_configuration["Spotify_Authorize:Authorize_url"]);
        }
        [HttpGet]
        [Route("/callback")]
        public ContentResult SetToken(string code)
        {
            string responseString = "";
            if (code.Length > 0)
            {
                using (HttpClient client = new HttpClient())
                {
                    Console.WriteLine(Environment.NewLine + "Your basic bearer: " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(_configuration["Spotify_Authorize:client_id"] + ":" + _configuration["Spotify_Authorize:client_server"])));
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(_configuration["Spotify_Authorize:client_id"] + ":" + _configuration["Spotify_Authorize:client_server"])));
                    FormUrlEncodedContent formContent = new FormUrlEncodedContent(new[]
                    {
                        new KeyValuePair<string, string>("code", code),
                        new KeyValuePair<string, string>("redirect_uri", _configuration["Spotify_Authorize:redirect_uri"]),
                        new KeyValuePair<string, string>("grant_type", "authorization_code"),
                    });
                    var response = client.PostAsync("https://accounts.spotify.com/api/token", formContent).Result;
                    var responseContent = response.Content;
                    responseString = responseContent.ReadAsStringAsync().Result;
                    JObject json = JObject.Parse(responseContent.ReadAsStringAsync().Result);
                    Token.access_token = json["access_token"].ToString();
                    Token.refresh_token = json["refresh_token"].ToString();
                    Token.token_type = json["token_type"].ToString();
                    Token.scope = json["scope"].ToString();
                    Token.expires_in = json["expires_in"].ToString();

                    HttpContext.Session.SetString("access_token", JsonConvert.SerializeObject(Token));
                }
            }
            return new ContentResult
            {
                ContentType = "application/json",
                Content = responseString
            };
        }
        [HttpGet("{usr_id}")]
        public JsonResult GetToken(int usr_id)
        {
            var session = JsonConvert.DeserializeObject<TokenModels>(HttpContext.Session.GetString("access_token"));
            string query = "EXEC InsertSpotifyToken @Id, @RefreshToken, @AccessToken, @TokenType, @Scope, @ExpiresIn";

            DataTable table = new DataTable();
            string SqlDataSource = _configuration.GetConnectionString("DefaultConnection");
            SqlDataReader myreader;
            using (SqlConnection myCon = new SqlConnection(SqlDataSource))
            {
                myCon.Open();
                using (SqlCommand mycomnand = new SqlCommand(query, myCon))
                {
                    mycomnand.Parameters.AddWithValue("@Id", usr_id);
                    mycomnand.Parameters.AddWithValue("@RefreshToken", session.refresh_token);
                    mycomnand.Parameters.AddWithValue("@AccessToken", session.access_token);
                    mycomnand.Parameters.AddWithValue("@TokenType", session.token_type);
                    mycomnand.Parameters.AddWithValue("@Scope", session.scope);
                    mycomnand.Parameters.AddWithValue("@ExpiresIn", session.expires_in);
                    myreader = mycomnand.ExecuteReader();
                    table.Load(myreader);
                    myreader.Close();
                }
            }
            Token.access_token = null;
            Token.refresh_token = null;
            Token.token_type = null;
            Token.scope = null;
            Token.expires_in = null;
            return new JsonResult(Token);
        }

        [HttpGet("{usr_id}")]
        public JsonResult Getautdb(int usr_id)
        {
            string query = "EXEC GetSpotifyTokenByUserId @usr_id";
            string SqlDataSource = _configuration.GetConnectionString("DefaultConnection");
            SqlDataReader myreader;
            using (SqlConnection myCon = new SqlConnection(SqlDataSource))
            {
                myCon.Open();
                using (SqlCommand mycomnand = new SqlCommand(query, myCon))
                {
                    mycomnand.Parameters.AddWithValue("@usr_id", usr_id);
                    myreader = mycomnand.ExecuteReader();
                    while (myreader.Read())
                    {
                        Token.access_token = myreader["AccessToken"].ToString();
                        Token.refresh_token = myreader["RefreshToken"].ToString();
                        Token.token_type = myreader["TokenType"].ToString();
                        Token.scope = myreader["Scope"].ToString();
                        Token.expires_in = myreader["ExpiresIn"].ToString();
                    }
                    myreader.Close();
                }
            }

            return new JsonResult(Token);
        }
        [HttpGet("{usr_id}")]
        public Task<string> GetRefreshToken(int usr_id)
        {
            Getautdb(usr_id);
            string responseString = "";
            var client = new HttpClient();

            FormUrlEncodedContent formContent = new FormUrlEncodedContent(new[]
                   {
                    new KeyValuePair<string, string>("client_id", _configuration["Spotify_Authorize:client_id"]),
                    new KeyValuePair<string, string>("client_secret", _configuration["Spotify_Authorize:client_server"]),
                    new KeyValuePair<string, string>("grant_type", "refresh_token"),
                    new KeyValuePair<string, string>("refresh_token", Token.refresh_token),

                });
            var response = client.PostAsync(_configuration["Spotify_Authorize:Token_url"], formContent).Result;

            var responseContent = response.Content;
            responseString = responseContent.ReadAsStringAsync().Result;
            JObject json = JObject.Parse(responseContent.ReadAsStringAsync().Result);

            Token.access_token = json["access_token"].ToString();
            Token.token_type = json["token_type"].ToString();
            Token.scope = json["scope"].ToString();
            Token.expires_in = json["expires_in"].ToString();

            string query = "EXEC UpdateSpotifyToken @usr_id, @access_token, @token_type, @scope, @expires_in";

            DataTable table = new DataTable();
            string SqlDataSource = _configuration.GetConnectionString("DefaultConnection");
            SqlDataReader myreader;
            using (SqlConnection myCon = new SqlConnection(SqlDataSource))
            {
                myCon.Open();
                using (SqlCommand mycomnand = new SqlCommand(query, myCon))
                {
                    mycomnand.Parameters.AddWithValue("@access_token", Token.access_token);
                    mycomnand.Parameters.AddWithValue("@token_type", Token.token_type);
                    mycomnand.Parameters.AddWithValue("@scope", Token.scope);
                    mycomnand.Parameters.AddWithValue("@expires_in", Token.expires_in);
                    mycomnand.Parameters.AddWithValue("@usr_id", usr_id);
                    myreader = mycomnand.ExecuteReader();
                    table.Load(myreader);
                    myreader.Close();
                }
            }
            return (response.Content.ReadAsStringAsync());
        }
        [HttpGet("{usr_id}/{playlist}")]
        public async Task<IActionResult> GetPlaylistTracks(int usr_id, string playlist)
        {
            // Token yenileme
            await GetRefreshToken(usr_id);
            Getautdb(usr_id);

            // Spotify Playlist Items API URL'si
            string url = $"https://api.spotify.com/v1/playlists/{playlist}/tracks";

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token.access_token);

                // Spotify API'sini çağır
                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var json = JObject.Parse(jsonResponse);

                    // Şarkı bilgilerini al
                    var tracks = json["items"]
                        .Select(item => new
                        {
                            TrackName = item["track"]["name"]?.ToString(),
                            Artists = string.Join(", ", item["track"]["artists"].Select(a => a["name"]?.ToString())),
                            Album = item["track"]["album"]["name"]?.ToString(),
                            DurationMs = item["track"]["duration_ms"]?.ToObject<int>(),
                            Image = item["track"]["album"]["images"]?.FirstOrDefault()?["url"]?.ToString() ?? ""
                        })
                        .ToList();

                    // Bilgileri döndür
                    return Ok(tracks);
                }

                // Hata durumunda mesaj
                return BadRequest("Spotify'dan oynatma listesindeki şarkılar alınamadı.");
            }
        }
        [HttpGet("{usr_id}")]
        public async Task<IActionResult> GetUserPlaylists(int usr_id)
        {
            // Token yenileme
            await GetRefreshToken(usr_id);
            Getautdb(usr_id);

            // Spotify Playlists API URL'si
            string url = "https://api.spotify.com/v1/me/playlists";

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token.access_token);

                // Spotify API'sini çağır
                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var json = JObject.Parse(jsonResponse);

                    // Playlist bilgilerini al
                    var playlists = json["items"]
                        .Select(p => new
                        {
                            Id = p["id"]?.ToString(),
                            Name = p["name"]?.ToString(),
                            Description = p["description"]?.ToString(),
                            Image = p["images"]?.FirstOrDefault()?["url"]?.ToString() ?? "", // Görsel yoksa boş string döner
                            Owner = p["owner"]["display_name"]?.ToString()
                        })
                        .ToList();

                    // Bilgileri döndür
                    return Ok(playlists);
                }

                // Hata durumunda mesaj
                return BadRequest("Spotify'dan oynatma listeleri alınamadı.");
            }
        }
        [HttpGet("{usr_id}")]
        public async Task<IActionResult> GetCurrentlyPlayRealtime(int usr_id)
        {
            // Token yenileme
            await GetRefreshToken(usr_id);
            Getautdb(usr_id);

            // Spotify Currently Playing API URL'si
            string url = "https://api.spotify.com/v1/me/player/currently-playing";

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token.access_token);

                // Spotify API'sini çağır
                var response = await client.GetAsync(url);
                if (response.StatusCode == HttpStatusCode.NoContent)
                {
                    return Ok("Şu anda herhangi bir şarkı çalınmıyor.");
                }

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var json = JObject.Parse(jsonResponse);

                    // Şarkı bilgilerini al
                    string trackName = json["item"]["name"]?.ToString();
                    var artists = json["item"]["artists"];
                    string artistNames = string.Join(", ", artists.Select(a => a["name"]?.ToString()));
                    var images = json["item"]["album"]["images"];
                    string imageUrl = images.FirstOrDefault()?["url"]?.ToString();
                    string query = "EXEC UpsertSpotifyMusic @UserId, @MusicName, @ArtistName";


                    string SqlDataSource = _configuration.GetConnectionString("DefaultConnection");
                    using (SqlConnection myCon = new SqlConnection(SqlDataSource))
                    {
                        myCon.Open();
                        using (SqlCommand cmd = new SqlCommand(query, myCon))
                        {
                            cmd.Parameters.AddWithValue("@UserId", usr_id);
                            cmd.Parameters.AddWithValue("@MusicName", trackName);
                            cmd.Parameters.AddWithValue("@ArtistName", artistNames);

                            cmd.ExecuteNonQuery();
                        }
                    }
                    // Bilgileri döndür
                    return Ok(new
                    {
                        Artist = artistNames,
                        Track = trackName,
                        ImageUrl = imageUrl  // Resim URL'sini yanıta ekliyoruz
                    });
                }
                // Hata durumunda mesaj
                return BadRequest("Spotify'dan bilgi alınamadı.");
            }
        }
        [HttpGet("{id}/{musicName}/{artistName}")]
        public async Task<IActionResult> GetUsersBySong(int id, string musicName, string artistName)
        {
            if (string.IsNullOrEmpty(musicName) || string.IsNullOrEmpty(artistName))
            {
                return BadRequest("Music name and artist name are required.");
            }

            var users = new List<object>(); // Users listesini nesne listesi olarak oluşturuyoruz

            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    await connection.OpenAsync();

                    string query = "EXEC GetUsersBySongAndArtist @usrıd, @MusicName, @ArtistName";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@usrıd", id);
                        command.Parameters.AddWithValue("@MusicName", musicName);
                        command.Parameters.AddWithValue("@ArtistName", artistName);

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var user = new
                                {
                                    Username = reader["Username"].ToString(),
                                    Id = reader["Id"].ToString()
                                };
                                users.Add(user); // Kullanıcıyı nesne olarak ekliyoruz
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Internal server error: {ex.Message}");
                }
            }

            return Ok(users); // Kullanıcıları JSON formatında döndürüyoruz
        }
        [HttpGet("{usr_id}")]
        public async Task<IActionResult> GetPlayerState(int usr_id)
        {
            await GetRefreshToken(usr_id);
            Getautdb(usr_id);

            string url = "https://api.spotify.com/v1/me/player";

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token.access_token);

                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    var playerState = JsonConvert.DeserializeObject<dynamic>(responseBody);

                    bool isPlaying = playerState["is_playing"];

                    return Ok(new { isPlaying });
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    return BadRequest($"Spotify API hatası: {error}");
                }
            }
        }
        [HttpPut("{usr_id}")]
        public async Task<IActionResult> GetCurrentlyPlay(int usr_id)
        {
            // Token yenileme
            await GetRefreshToken(usr_id);
            Getautdb(usr_id);

            string url = "https://api.spotify.com/v1/me/player/play";

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token.access_token);

                // Boş bir JSON body ekle
                var requestBody = new StringContent("{}", Encoding.UTF8, "application/json");

                var response = await client.PutAsync(url, requestBody);

                if (response.IsSuccessStatusCode)
                {
                    return Ok("Şarkı başarıyla başlatıldı.");
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    return BadRequest($"Spotify API hatası: {error}");
                }
            }
        }
        [HttpPut("{usr_id}")]
        public async Task<IActionResult> GetCurrentlyPause(int usr_id)
        {
            // Token yenileme
            await GetRefreshToken(usr_id);
            Getautdb(usr_id);

            string url = "https://api.spotify.com/v1/me/player/pause";

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token.access_token);

                // Boş bir JSON body ekle
                var requestBody = new StringContent("{}", Encoding.UTF8, "application/json");

                var response = await client.PutAsync(url, requestBody);

                if (response.IsSuccessStatusCode)
                {
                    return Ok("Şarkı başarıyla durduruldu.");
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    return BadRequest($"Spotify API hatası: {error}");
                }
            }
        }
        [HttpGet("{usr_id}")]
        public string GetProfiles(int usr_id)
        {
            Getautdb(usr_id);
            string url = _configuration["Spotify_Authorize:profiles"];
            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(url);
            webRequest.Method = "GET";
            webRequest.ContentType = "application/json";
            webRequest.Accept = "application/json";
            webRequest.Headers.Add("Authorization: Bearer " + Token.access_token);
            HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
            String json = "";
            using (Stream respStr = resp.GetResponseStream())
            {
                using (StreamReader rdr = new StreamReader(respStr, Encoding.UTF8))
                {
                    json = rdr.ReadToEnd();
                    rdr.Close();
                    if (json != "")
                    {
                        JObject json1 = JObject.Parse(json);
                        string name = json1["id"].ToString();
                        string name1 = json1["email"].ToString();
                        profil.id = name;
                        profil.email = name1;
                        string query = @"insert into spotify_users (id,email,usr_id)
                                              values(@id,@email,@usr_id)";
                        DataTable table = new DataTable();
                        string SqlDataSource = _configuration.GetConnectionString("DefaultConnection");
                        SqlDataReader myreader;
                        using (SqlConnection myCon = new SqlConnection(SqlDataSource))
                        {
                            myCon.Open();
                            using (SqlCommand mycomnand = new SqlCommand(query, myCon))
                            {
                                mycomnand.Parameters.AddWithValue("@id", profil.id);
                                mycomnand.Parameters.AddWithValue("@email", profil.email);
                                mycomnand.Parameters.AddWithValue("@usr_id", usr_id);

                                myreader = mycomnand.ExecuteReader();
                                table.Load(myreader);
                                myreader.Close();
                            }
                        }
                    }
                    else { json = "No Element"; }
                }
            }
            return "e-mail: " + profil.email + "\nid: " + profil.id;
        }
    }
}