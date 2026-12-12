class Shape
{
    public int Sides;

    public Shape(int sides) => this.Sides = sides;
}

class Square : Shape
{
    public Square(int half)
        : base(/*[*/half * 2/*]*/)
    {
    }
}

class Program
{
    static void Main()
    {
        if (new Square(2).Sides != 4)
        {
            throw new System.Exception("A square should have 4 sides.");
        }
    }
}
