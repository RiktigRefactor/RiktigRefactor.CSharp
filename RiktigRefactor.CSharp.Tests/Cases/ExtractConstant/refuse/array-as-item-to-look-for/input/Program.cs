using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    class Bumping : IEqualityComparer<int[]>
    {
        public bool Equals(int[] left, int[] right) => left.SequenceEqual(right);

        public int GetHashCode(int[] numbers) => numbers[0]++;
    }

    static readonly HashSet<int[]> Known = new HashSet<int[]>(new Bumping());

    static bool IsKnown() => Known.Contains(/*[*/new[] { 1, 2 }/*]*/);

    static void Main()
    {
        Known.Add(new[] { 1, 2 });
        IsKnown();
        Check(IsKnown(), true);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
