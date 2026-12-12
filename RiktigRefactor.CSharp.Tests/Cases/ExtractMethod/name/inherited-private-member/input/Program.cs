class Shape
{
    private string Secret() => "shape";

    public string Reveal() => this.Secret();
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
        if (square.Twice(4) != 8 || square.Reveal() != "shape")
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
