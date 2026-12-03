using System.Collections.Generic;
using ObjectFinder.Model;

namespace ObjectFinder.View
{
    public interface IUserInterface
    {
        void DisplayMenu(List<Item> items);
        string ReadChoice();
        void ShowPath(Item item);
        void ShowError(string message);

    }
}
