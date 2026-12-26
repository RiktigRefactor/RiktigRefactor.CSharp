using System;

class Program
{
    struct Box
    {
        public int Size;

        public int Grow() => ++Size;
    }

    static int Bigger(Box box)
    {
        box.Grow();
        return box.Size;
    }

    static int Run()
    {
        var box = new Box();
        var bigger = /*|*/Bigger(box);
        return bigger * 10 + box.Size;
    }

    static void Main()
    {
        Check(Run(), 10);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
