class Shape
{
    public string Describe() => "shape";
}

class Square : Shape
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
        var square = new Square();
        if (square.Twice(4) != 8 || square.Describe() != "shape")
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
