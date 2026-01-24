using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Nippo2.Data.Helpers;

public class DictionaryGuidIntComparer : ValueComparer<Dictionary<Guid, int>>
{
    public DictionaryGuidIntComparer()
        : base(
            (d1, d2) => CompareDictionaries(d1, d2),
            d => GetHash(d),
            c => c.ToDictionary(kvp => kvp.Key, kvp => kvp.Value)
        ) { }

    private static int GetHash(Dictionary<Guid, int> dict)
    {
        if (dict is null)
            return 0;

        var hashCode = default(HashCode);
        foreach (var kvp in dict)
        {
            hashCode.Add(kvp.Key);
            hashCode.Add(kvp.Value);
        }

        return hashCode.ToHashCode();
    }

    private static bool CompareDictionaries(Dictionary<Guid, int>? dict1, Dictionary<Guid, int>? dict2)
    {
        if (ReferenceEquals(dict1, dict2))
            return true;
        if (dict1 is null || dict2 is null)
            return false;
        if (dict1.Count != dict2.Count)
            return false;

        foreach (var kvp in dict1)
        {
            if (!dict2.TryGetValue(kvp.Key, out var value) || value != kvp.Value)
                return false;
        }

        return true;
    }
}
