using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Nippo2.Data.Helpers;

public class ListStringComparer : ValueComparer<List<string>>
{
    public ListStringComparer()
        : base(
            (c1, c2) => c1!.SequenceEqual(c2!),
            c => c.Aggregate(0, (hash, item) => HashCode.Combine(hash, item.GetHashCode())),
            c => c.ToList()
        ) { }
}
