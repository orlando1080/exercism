using System;
using System.Collections.Generic;

public static class BinarySearch
{
    public static int Find(int[] input, int value)
    {
        int low = 0;
        int high = input.Length - 1;

        while (low <= high)
        {
            int mid = low + (high - low) / 2; // Prevent potential overflow

            if (input[mid] == value)
            {
                return mid; // Value found at index mid
            }
            else if (input[mid] < value)
            {
                low = mid + 1; // Search in the right half
            }
            else
            {
                high = mid - 1; // Search in the left half
            }
        }

        return -1; // Value not found
    }
}