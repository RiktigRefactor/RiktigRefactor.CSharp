interface IShape
{
    int Area(int side) => side * side;
}

class Square : IShape
{
    public int Twice(int value)
    {
        return /*[*/value * 2/*]*/;
    }
}

class Program
{
    static void Main()
    {
        IShape shape = new Square();
        if (new Square().Twice(4) != 8 || shape.Area(2) != 4)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
