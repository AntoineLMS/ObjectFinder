using System.Collections.Generic;
using ObjectFinder.Model;

namespace ObjectFinder.Services
{
    public interface IDataSource
    {
        List<Item> GetItems();
    }
}
