class Circle
{
    public int Radius { get; set; } = 2;

    public int Diameter => Extracted();

    private int Extracted() => this.Radius * 2;
}

class Program
{
    static void Main()
    {
        if (new Circle().Diameter != 4)
        {
            throw new System.Exception("The diameter should be 4.");
        }
    }
}
