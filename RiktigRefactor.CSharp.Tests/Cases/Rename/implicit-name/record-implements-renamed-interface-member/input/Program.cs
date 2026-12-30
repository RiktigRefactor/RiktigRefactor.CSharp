interface IPair
{
    void /*|*/Deconstruct(out int first, out int second) => (first, second) = (0, 0);
}

record Point(int X, int Y) : IPair;

class Program
{
    static void Main()
    {
        var point = new Point(1, 2);
        point.Deconstruct(out var x, out _);
        ((IPair)point).Deconstruct(out var first, out _);
        if (first != x)
        {
            throw new System.Exception("The record's own Deconstruct must implement the interface.");
        }
    }
}
