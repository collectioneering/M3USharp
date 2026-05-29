namespace M3USharper.Tests;

public class HexConversion_Tests
{
    [Fact]
    public void DecodeHex_Empty_Success()
    {
        Assert.Equal(Array.Empty<byte>(), HexConversion.DecodeHex(""));
        Assert.Equal(Array.Empty<byte>(), HexConversion.DecodeHex("0x"));
    }

    [Fact]
    public void DecodeHex_Valid_Success()
    {
        Assert.Equal(new byte[] { 0x1a, 0x2b, 0x3c, 0x4d }, HexConversion.DecodeHex("1a2b3c4d"));
        Assert.Equal(new byte[] { 0x1a, 0x2b, 0x3c, 0x4d }, HexConversion.DecodeHex("0x1a2b3c4d"));
    }

    [Fact]
    public void DecodeHex_Invalid_Fails()
    {
        foreach ((char c, byte v) in s_mapValid)
        {
            Assert.Equal([(byte)(0x10 | v)], HexConversion.DecodeHex($"1{c}"));
            Assert.Equal([(byte)(0x10 | v)], HexConversion.DecodeHex($"0x1{c}"));
        }
        var setInvalid = new HashSet<char>();
        for (int i = 0; i < 256; i++)
        {
            setInvalid.Add((char)i);
        }
        setInvalid.ExceptWith(s_mapValid.Keys);
        foreach (char c in setInvalid)
        {
            Assert.Throws<ArgumentException>(() => HexConversion.DecodeHex($"1{c}"));
            Assert.Throws<ArgumentException>(() => HexConversion.DecodeHex($"0x1{c}"));
        }
    }

    [Fact]
    public void DecodeHex_InvalidDataLength_Fails()
    {
        Assert.Throws<ArgumentException>(() => HexConversion.DecodeHex("1a2b3c4"));
        Assert.Throws<ArgumentException>(() => HexConversion.DecodeHex("0x1a2b3c4"));
    }

    private static readonly Dictionary<char, byte> s_mapValid = new()
    {
        { '0', 0x00 },
        { '1', 0x01 },
        { '2', 0x02 },
        { '3', 0x03 },
        { '4', 0x04 },
        { '5', 0x05 },
        { '6', 0x06 },
        { '7', 0x07 },
        { '8', 0x08 },
        { '9', 0x09 },
        { 'a', 0x0a },
        { 'b', 0x0b },
        { 'c', 0x0c },
        { 'd', 0x0d },
        { 'e', 0x0e },
        { 'f', 0x0f },
        { 'A', 0x0a },
        { 'B', 0x0b },
        { 'C', 0x0c },
        { 'D', 0x0d },
        { 'E', 0x0e },
        { 'F', 0x0f },
    };
}
