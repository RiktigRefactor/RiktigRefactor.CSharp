struct Point
{
    public int X;
    public int Y;

    public readonly int Sum()
    {
        return Extracted();
    }

    private readonly int Extracted() => this.X + this.Y;
}

class Program
{
    static void Main()
    {
        var point = new Point { X = 3, Y = 4 };
        if (point.Sum() != 7)
        {
            throw new System.Exception("The sum should be 7.");
        }
    }
}
