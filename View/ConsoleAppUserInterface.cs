using System;
using System.Collections.Generic;
using ObjectFinder.Model;

namespace ObjectFinder.View;

public class ConsoleAppUserInterface : IUserInterface
{
    public void DisplayMenu(List<Item> items)
    {
        Console.WriteLine($"Menu\n");
        for (int i = 0; i < items.Count; i++)
            Console.WriteLine($"[{i + 1}] - {items[i].Name}");

        Console.WriteLine($"[q] - Quit\n\n What item would you like to search for ?");
    }

    public string ReadChoice()
    {
        var choice = Console.ReadLine();
        Console.WriteLine();
        return choice;
    }

    public void ShowError(string message) => Console.WriteLine(message);

    public void ShowPath(Item item)
    {
        for(int i = 0; i < item.Path.Count; i++)
            Console.WriteLine($"{i+1}. {item.Path[i]}");
        Console.WriteLine();
    }
}
