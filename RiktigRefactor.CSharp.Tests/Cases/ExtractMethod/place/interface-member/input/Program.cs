interface IShape
{
    int Sides { get; }

    int Corners() => /*[*/this.Sides * 1/*]*/;
}

class Square : IShape
{
    public int Sides => 4;
}

class Program
{
    static void Main()
    {
        IShape shape = new Square();
        if (shape.Corners() != 4)
        {
            throw new System.Exception("A square should have 4 corners.");
        }
    }
}
