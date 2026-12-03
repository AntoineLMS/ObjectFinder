using ObjectFinder;
using ObjectFinder.Model;
using ObjectFinder.Services;
using ObjectFinder.View;

namespace ObjectFinderTest;

internal class DummyDataSource(params Item[] items) : IDataSource
{
    private readonly List<Item> _items = [.. items];

    public List<Item> GetItems() => _items;
}

internal class DummyUserInterface(string[] inputs) : IUserInterface
{
    private int _inputIndex = 0;
    public int DisplayMenuCount { get; private set; } = 0;

    public void DisplayMenu(List<Item> items) => DisplayMenuCount++;

    public string ReadChoice() => inputs[_inputIndex++];

    public void ShowError(string message) { }

    public void ShowPath(Item item) { }
}

[TestClass]
public class UITests
{
    private static Item NewItem(string name, string[] path) => new(name, ["dummy place"]);
    
    private static App NewApp(IUserInterface ui, params Item[] items)
=> new(new DummyDataSource(items), ui);


    [TestMethod]
    public void RunAndQuit()
    {
        var ui = new DummyUserInterface(["q"]);
        var app = NewApp(ui);
        app.Run();
        Assert.AreEqual(1, ui.DisplayMenuCount);
    }
}
