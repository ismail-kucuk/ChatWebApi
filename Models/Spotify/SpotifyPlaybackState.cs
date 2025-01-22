public class SpotifyPlaybackState
{
    public bool IsPlaying { get; set; }
    public SpotifyTrack Item { get; set; }
}

public class SpotifyTrack
{
    public string Id { get; set; }
    public string Name { get; set; }
    public SpotifyArtist[] Artists { get; set; }
}

public class SpotifyArtist
{
    public string Name { get; set; }
}