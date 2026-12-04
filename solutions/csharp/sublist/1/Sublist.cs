using System;
using System.Collections.Generic;
using System.Linq;

public enum SublistType
{
    Equal,
    Unequal,
    Superlist,
    Sublist
}

public static class Sublist
{
    public static SublistType Classify<T>(List<T> list1, List<T> list2)
        where T : IComparable
    {
        if (list1.SequenceEqual(list2)) return SublistType.Equal;

        if (IsSublist(list1, list2)) return SublistType.Sublist;

        return IsSublist(list2, list1) ? SublistType.Superlist : SublistType.Unequal;
    }

    private static bool IsSublist<T>(List<T> list1, List<T> list2)
    where T : IComparable
    {
        if (list1.Count == 0)
        {
            return true; // An empty list is a sublist of any list
        }

        for (int i = 0; i <= list2.Count - list1.Count; i++)
        {
            bool isSublist = !list1.Where((t, j) => t.CompareTo(list2[i + j]) != 0).Any();
            if (isSublist)
            {
                return true;
            }
        }
        return false;
    }
}