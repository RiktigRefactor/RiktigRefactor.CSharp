abstract class Shape
{
    public abstract int /*|*/Corners();
}

class Square : Shape
{
    public override int Corners() => 4;
}

class Program
{
    static void Main()
    {
        if (new Square().Corners() != 4)
        {
            throw new System.Exception("The result is not what it was.");
        }
    }
}
