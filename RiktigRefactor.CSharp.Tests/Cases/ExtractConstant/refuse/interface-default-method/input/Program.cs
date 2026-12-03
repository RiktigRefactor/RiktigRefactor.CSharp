interface IShape
{
    int Sides() => /*[*/4/*]*/;
}

class Square : IShape
{
}

class Program
{
    static void Main()
    {
        if (((IShape)new Square()).Sides() != 4)
        {
            throw new System.Exception("A square has 4 sides.");
        }
    }
}
