using System;

class Program
{
    [method: Obsolete("The attribute target is no name.", false)]
    static string Describe(int size, int[] sizes)
    {
        var method = size + 1;
        Check(method, 2);
        [method: Obsolete("The attribute target is no name.", false)]
        static int[] Twice(int[] values) => [.. values, .. values];
        sizes[method] = size > 0 ? method : 0;
        int[] chosen = size > 0 ? [method, sizes[method]] : [0];
        return $"{method:00} {string.Join(",", Twice([method]))} {string.Join(",", chosen)}";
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
