using System.Collections.Generic;

namespace ObjectFinder.Model
{
    public class Item(string name, List<string> path)
    {
        public readonly string Name = name;
        public readonly List<string> Path = path;

    }
}