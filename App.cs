using System.Collections.Generic;
using System.Linq;
using ObjectFinder.Model;
using ObjectFinder.Services;
using ObjectFinder.View;


namespace ObjectFinder
{
    public class App(IDataSource source, IUserInterface userInterface)
    {
        private const string QUIT = "q";
        private const string INVALID = "User keyboard entry is invalid.";
        public List<Item> ItemList = source.GetItems().OrderBy(a => a.Name).ToList();

        public void Run()
        {
            int choice;
            string userChoice;

            while (true)
            {
                userInterface.DisplayMenu(ItemList);
                userChoice = userInterface.ReadChoice();

                if (userChoice == QUIT)
                    return;

                if (string.IsNullOrWhiteSpace(userChoice) || !TryGetItemById())
                    userInterface.ShowError(INVALID);
                else
                    userInterface.ShowPath(ItemList[choice - 1]);
            }

            bool TryGetItemById() => int.TryParse(userChoice, out choice) 
                                        && choice <= ItemList.Count 
                                        && choice > 0;
        }
    }
}
        