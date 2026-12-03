using System.Collections.Generic;
using System.IO;
using ObjectFinder.Model;

namespace ObjectFinder.Services
{
    public class FileDataService(string filePath) : IDataSource
    {
        public List<Item> GetItems() => FileDataParser.Parse(File.ReadAllLines(filePath));

    }
}