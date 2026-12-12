struct Point
{
    public int X;

    public int Twice
    {
        readonly get { return Extracted(); }
        set { this.X = value / 2; }
    }

    private readonly int Extracted() => this.X * 2;
}

class Program
{
    static void Main()
    {
        var point = new Point { X = 3 };
        if (point.Twice != 6)
        {
            throw new System.Exception("Twice should be 6.");
        }
    }
}
