
using System;
using System.Collections.Generic;

public static class Arrays
{
    /// <summary>
    /// This function will produce an array of size 'length' starting with 'number' followed by multiples of 'number'.
    /// For example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}.
    /// Assume that length is a positive integer greater than 0.
    /// </summary>
    /// <returns>Array of doubles that are the multiples of the supplied number.</returns>
    public static double[] MultiplesOf(double number, int length)
    {
        // TODO Problem 1 Start

        // PLAN:
        // Step 1: Create a new double array with the requested length.
        // Step 2: Use a for loop to visit every position in the array.
        // Step 3: Multiply the supplied number by the current index plus one.
        // Step 4: Store the calculated multiple in the current position.
        // Step 5: Repeat until every position has a value.
        // Step 6: Return the completed array.

        double[] result = new double[length];

        for (int i = 0; i < length; i++)
        {
            result[i] = number * (i + 1);
        }

        return result;
    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'.
    /// The function modifies the existing list instead of returning a new list.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        // TODO Problem 2 Start

        // PLAN:
        // Step 1: Use a for loop to repeat the rotation the requested number of times.
        // Step 2: Save the last element of the list in a temporary variable.
        // Step 3: Remove the last element from the list.
        // Step 4: Insert the saved element at the beginning of the list (index 0).
        // Step 5: Repeat these steps until all rotations are completed.
        // Step 6: The original list will now contain the rotated elements.

        if (data.Count == 0)
        {
            return;
        }

        amount %= data.Count;
        if (amount < 0)
        {
            amount += data.Count;
        }

        if (amount == 0)
        {
            return;
        }

        data.Reverse();
        data.Reverse(0, amount);
        data.Reverse(amount, data.Count - amount);
    }
}

