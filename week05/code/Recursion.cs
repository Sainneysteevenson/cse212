using System;
using System.Collections.Generic;

public class Recursion
{
    /// <summary>
    /// Find the sum of 1^2 + 2^2 + ... + n^2.
    /// </summary>
    public static int SumSquaresRecursive(int n)
    {
        if (n <= 0)
            return 0;

        return n * n + SumSquaresRecursive(n - 1);
    }

    /// <summary>
    /// Insert permutations of length 'size' from 'letters' into 'results'.
    /// </summary>
    public static void PermutationsChoose(List<string> results, string letters, int size, string word = "")
    {
        if (word.Length == size)
        {
            results.Add(word);
            return;
        }

        for (int i = 0; i < letters.Length; i++)
        {
            char chosen = letters[i];
            PermutationsChoose(results, letters.Remove(i, 1), size, word + chosen);
        }
    }

    /// <summary>
    /// Count the ways to climb a staircase using steps of 1, 2, or 3.
    /// </summary>
    public static decimal CountWaysToClimb(int s, Dictionary<int, decimal>? remember = null)
    {
        remember ??= new Dictionary<int, decimal>();

        if (s <= 0)
            return 0;
        if (s == 1)
            return 1;
        if (s == 2)
            return 2;
        if (s == 3)
            return 4;

        if (remember.TryGetValue(s, out decimal cachedWays))
            return cachedWays;

        decimal ways = CountWaysToClimb(s - 1, remember)
                     + CountWaysToClimb(s - 2, remember)
                     + CountWaysToClimb(s - 3, remember);

        remember[s] = ways;
        return ways;
    }

    /// <summary>
    /// Insert every binary string represented by 'pattern' into 'results'.
    /// </summary>
    public static void WildcardBinary(string pattern, List<string> results)
    {
        int wildcardIndex = pattern.IndexOf('*');
        if (wildcardIndex == -1)
        {
            results.Add(pattern);
            return;
        }

        string prefix = pattern[..wildcardIndex];
        string suffix = pattern[(wildcardIndex + 1)..];
        WildcardBinary(prefix + "0" + suffix, results);
        WildcardBinary(prefix + "1" + suffix, results);
    }

    /// <summary>
    /// Insert all maze paths from (0, 0) to the end square into 'results'.
    /// </summary>
    public static void SolveMaze(List<string> results, Maze maze, int x = 0, int y = 0,
        List<ValueTuple<int, int>>? currPath = null)
    {
        currPath ??= new List<ValueTuple<int, int>>();

        if (!maze.IsValidMove(currPath, x, y))
            return;

        currPath.Add((x, y));

        if (maze.IsEnd(x, y))
        {
            results.Add(currPath.AsString());
        }
        else
        {
            SolveMaze(results, maze, x + 1, y, currPath);
            SolveMaze(results, maze, x - 1, y, currPath);
            SolveMaze(results, maze, x, y + 1, currPath);
            SolveMaze(results, maze, x, y - 1, currPath);
        }

        currPath.RemoveAt(currPath.Count - 1);
    }
}