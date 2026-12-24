using System;

class Program
{
    static void Move(ref int second, ref int first) => (first, second) = (0, first);

    static void Main()
    {
        int a = 1, b = 2;
        Move(ref b, ref a);
        Check(a + " " + b, "0 1");
        int[] items = [3, 4];
        Move(first: ref items[0], second: ref items[1]);
        Check(items[0] + " " + items[1], "0 3");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
