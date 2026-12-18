using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Client.Extensions;

public static class ObservableCollectionExtentions
{
    public static void ReplaceAll<T>(this ObservableCollection<T> collection, IEnumerable<T> items)
    {
        collection.Clear();
        foreach (var item in items)
            collection.Add(item);
    }
}
