using System.Collections;

public static class FlattenArray
{
    public static IEnumerable Flatten(IEnumerable input)
    {
        foreach (object item in input)
        {
            if (item is IEnumerable enumerable)
            {
                foreach (object innerItem in Flatten(enumerable))
                {
                    yield return innerItem;
                }
            }
            else if (item is not null)
            {
                yield return item;
            }
        }
    }
}