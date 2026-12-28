using System.Linq;

class Program
{
    static int Twice(int size) => size * 2;

    static void Main()
    {
        var big = from number in new[] { 1, 2, 3 } where number > 1 && /*|*/Twice(number) > 4 select number;
        Check(big.Single(), 3);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
