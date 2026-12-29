namespace GameStatsManager.Algorithms;

/// <summary>Hand-written stable merge sort, O(n log n). The input is not modified.</summary>
public static class MergeSort
{
    public static List<T> Sort<T>(IEnumerable<T> items, IComparer<T> comparer)
    {
        var list = items.ToList();
        if (list.Count < 2) return list;

        int middle = list.Count / 2;
        var left = Sort(list.Take(middle), comparer);
        var right = Sort(list.Skip(middle), comparer);
        return Merge(left, right, comparer);
    }

    private static List<T> Merge<T>(List<T> left, List<T> right, IComparer<T> comparer)
    {
        var result = new List<T>(left.Count + right.Count);
        int l = 0, r = 0;

        while (l < left.Count && r < right.Count)
        {
            // "<= 0" takes from the left on ties, which keeps the sort stable.
            if (comparer.Compare(left[l], right[r]) <= 0) result.Add(left[l++]);
            else result.Add(right[r++]);
        }

        while (l < left.Count) result.Add(left[l++]);
        while (r < right.Count) result.Add(right[r++]);
        return result;
    }
}
