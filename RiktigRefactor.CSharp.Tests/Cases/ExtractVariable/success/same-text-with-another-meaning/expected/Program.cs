using System;

class Program
{
    class Box
    {
        public int size = 5;
    }

    static void Main()
    {
        var size = 2;
        Func<int, int> next = size => size + 1;
        var box = new Box { size = 7 };
        var extracted = size + 1;
        Check(extracted, 3);
        Check(next(1) + box.size, 9);
        Check($"size + 1 = {extracted}", "size + 1 = 3");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
