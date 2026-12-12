class Shape(int sides)
{
    public int Sides => sides;
}

class Square() : Shape(/*[*/2 * 2/*]*/);

class Program
{
    static void Main()
    {
        if (new Square().Sides != 4)
        {
            throw new System.Exception("A square should have 4 sides.");
        }
    }
}
