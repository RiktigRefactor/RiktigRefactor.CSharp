using System;

class Program
{
    static void /*|*/Move(ref int first, ref int second) => (first, second) = (0, first);

    static void Main()
    {
        int a = 1, b = 2;
        Move(ref a, ref b);
        Check(a + " " + b, "0 1");
        int[] items = [3, 4];
        Move(ref items[0], ref items[1]);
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
