public static class Knapsack
{
    public static int MaximumValue(int maximumWeight, (int weight, int value)[] items)
    {
        if (items.Length is 0 || (items.Length is 1 && items[0].weight > maximumWeight)) return 0;

        int[,] knapsackTable = new int[items.Length + 1, maximumWeight + 1];

        for (int i = 0; i < items.Length; i++)
        {
            knapsackTable[i, 0] = 0;
        }

        for (int j = 0; j < maximumWeight; j++)
        {
            knapsackTable[0, j] = 0;
        }

        for (int i = 1; i <= items.Length; i++)
        {
            for (int j = 1; j <= maximumWeight; j++)
            {
                if (items[i - 1].weight <= j)
                {
                    int includeValue = items[i - 1].value + knapsackTable[i - 1, j - items[i -1].weight];

                    int excludeValue = knapsackTable[i - 1, j];

                    knapsackTable[i, j] = Math.Max(includeValue, excludeValue);
                }
                else
                {
                    knapsackTable[i, j] = knapsackTable[i - 1, j];
                }
            }
        }

        return  knapsackTable[items.Length, maximumWeight];
    }
}