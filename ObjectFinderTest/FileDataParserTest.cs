using ObjectFinder.Services;

namespace ObjectFinder.ObjectFinderTest;

[TestClass]
public sealed class FileDataParserTest
{
    [TestMethod]
    public void Parse_EmptyFile()
    {
        var items = FileDataParser.Parse(Array.Empty<string>());
        Assert.IsEmpty(items);
    }

    [TestMethod]
    public void Parse_ReturnCorrectPath()
    {
        var lines = new string[]
        {
            "+ Enter the building lobby.",
            "├──+ Go to the west hallway.",
            "|  ├──+ Enter the kitchen.",
            "|  |  ├──+ Open the pantry.",
            "|  |  |  └── Item: Granola Bars"
        };
        var items = FileDataParser.Parse(lines);
        Assert.HasCount(1, items);
        Assert.AreEqual("Granola Bars", items[0].Name);
    }
}

