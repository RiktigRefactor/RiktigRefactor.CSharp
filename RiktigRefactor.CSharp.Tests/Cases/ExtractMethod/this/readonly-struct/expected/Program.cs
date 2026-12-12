readonly struct Point
{
    public Point(int x, int y)
    {
        this.X = x;
        this.Y = y;
    }

    public int X { get; }

    public int Y { get; }

    public int Sum()
    {
        return Extracted();
    }

    private int Extracted() => this.X + this.Y;
}

class Program
{
    static void Main()
    {
        if (new Point(3, 4).Sum() != 7)
        {
            throw new System.Exception("The sum should be 7.");
        }
    }
}
