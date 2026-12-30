using System;

class Program
{
    [method: Obsolete("The attribute target is no name.", false)]
    static string Describe(int size, int[] sizes)
    {
        Check(/*[*/size + 1/*]*/, 2);
        [method: Obsolete("The attribute target is no name.", false)]
        static int[] Twice(int[] values) => [.. values, .. values];
        sizes[size + 1] = size > 0 ? size + 1 : 0;
        int[] chosen = size > 0 ? [size + 1, sizes[size + 1]] : [0];
        return $"{size + 1:00} {string.Join(",", Twice([size + 1]))} {string.Join(",", chosen)}";
    }

    static void Main() => Check(Describe(1, new int[3]), "02 2,2 2,2");

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
