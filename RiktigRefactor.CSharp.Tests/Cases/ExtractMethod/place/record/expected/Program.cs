record Point(int X, int Y)
{
    public int Manhattan()
    {
        int sum = Extracted();
        return sum;
    }

    private int Extracted()
    {
        var sum = this.X + this.Y;
        return sum;
    }
}

class Program
{
    static void Main()
    {
        if (new Point(3, 4).Manhattan() != 7)
        {
            throw new System.Exception("The distance should be 7.");
        }
    }
}
