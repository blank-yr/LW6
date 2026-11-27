using System.Collections;

namespace MyWebAPI.Tests.TestData;

public class HexColorClassData : IEnumerable<object[]>
{
    public IEnumerator<object[]> GetEnumerator()
    {
        yield return new object[] { "#FF0000", 255, 0, 0 };
        yield return new object[] { "#00FF00", 0, 255, 0 };
        yield return new object[] { "#0000FF", 0, 0, 255 };
        yield return new object[] { "#FFFFFF", 255, 255, 255 };
        yield return new object[] { "#000000", 0, 0, 0 };
        yield return new object[] { "123456", 18, 52, 86 };
        yield return new object[] { "#FFF", 255, 255, 255 };
        yield return new object[] { "#000", 0, 0, 0 };
        yield return new object[] { "F0A", 255, 0, 170 };
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public static class HexColorMemberData
{
    public static IEnumerable<object[]> ValidColorTuples =>
        new List<object[]>
        {
            new object[] { "#FF5733", 255, 87, 51 },
            new object[] { "#33FF57", 51, 255, 87 },
            new object[] { "#3357FF", 51, 87, 255 },
            new object[] { "AABBCC", 170, 187, 204 },
            new object[] { "#ABC", 170, 187, 204 }
        };

    public static IEnumerable<object[]> InvalidHexStrings =>
        new List<object[]>
        {
            new object[] { "#GGGGGG" },
            new object[] { "#12" },
            new object[] { "#12345" },
            new object[] { "#1234567" },
            new object[] { "   " },
            new object[] { "XYZ123" }
        };
}
