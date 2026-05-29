namespace M3USharper.Tests;

public class M3UReader_Tests
{
    private const string TestData = """
                                     #EXTM3U
                                     #EXT-X-VERSION:4
                                     #EXT-X-STREAM-INF:BANDWIDTH=488000,NAME="FPS:30.0",CODECS="avc1.42c015,mp4a.40.2",RESOLUTION=426x240
                                     chunklist_w223440927_b448000_t64RlBTOjMwLjA=.m3u8
                                     #EXT-X-STREAM-INF:BANDWIDTH=1258000,NAME="FPS:30.0",CODECS="avc1.4d401f,mp4a.40.2",RESOLUTION=854x480
                                     chunklist_w223440927_b1148000_t64RlBTOjMwLjA =.m3u8
                                     #EXT-X-STREAM-INF:BANDWIDTH=2028000,NAME="FPS:30.0",CODECS="avc1.4d401f,mp4a.40.2",RESOLUTION=960x540
                                     chunklist_w223440927_b1848000_t64RlBTOjMwLjA=.m3u8
                                     #EXT-X-STREAM-INF:BANDWIDTH=3396000,NAME="FPS:30.0",CODECS="avc1.4d401f,mp4a.40.2",RESOLUTION=1280x720
                                     chunklist_w223440927_b3096000_t64RlBTOjMwLjA =.m3u8
                                     """;

    [Fact]
    public void M3UReader_ValidData_ParsesCorrectly()
    {
        M3UFile file = M3UReader.Parse(TestData);

        Assert.Equal("4", file.Version);
        Assert.Equal(4, file.Streams.Count);
        Assert.Equivalent(new
        {
            Bandwidth = 488000L,
            Name = "FPS:30.0",
            Codecs = "avc1.42c015,mp4a.40.2",
            ResolutionWidth = 426,
            ResolutionHeight = 240,
            Path = "chunklist_w223440927_b448000_t64RlBTOjMwLjA=.m3u8"
        }, file.Streams[0]);
        Assert.Equivalent(new
        {
            Bandwidth = 1258000L,
            Name = "FPS:30.0",
            Codecs = "avc1.4d401f,mp4a.40.2",
            ResolutionWidth = 854,
            ResolutionHeight = 480,
            Path = "chunklist_w223440927_b1148000_t64RlBTOjMwLjA =.m3u8"
        }, file.Streams[1]);
        Assert.Equivalent(new
        {
            Bandwidth = 2028000L,
            Name = "FPS:30.0",
            Codecs = "avc1.4d401f,mp4a.40.2",
            ResolutionWidth = 960,
            ResolutionHeight = 540,
            Path = "chunklist_w223440927_b1848000_t64RlBTOjMwLjA=.m3u8"
        }, file.Streams[2]);
        Assert.Equivalent(new
        {
            Bandwidth = 3396000L,
            Name = "FPS:30.0",
            Codecs = "avc1.4d401f,mp4a.40.2",
            ResolutionWidth = 1280,
            ResolutionHeight = 720,
            Path = "chunklist_w223440927_b3096000_t64RlBTOjMwLjA =.m3u8"
        }, file.Streams[3]);
    }
}
