class Outer
{
    static int Scale(object value) => 1;

    public class Inner
    {
        public int Twice(int value)
        {
            return /*[*/value * 2/*]*/;
        }
    }

    public static int One() => Scale("x");
}

class Program
{
    static void Main()
    {
        if (new Outer.Inner().Twice(4) != 8 || Outer.One() != 1)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
