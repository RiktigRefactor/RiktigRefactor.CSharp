class Outer
{
    static int Scale(int value) => value * 10;

    public class Middle
    {
        public static int Twice(int value)
        {
            return /*[*/value * 2/*]*/;
        }

        public class Inner
        {
            public static int Ten() => Scale(1);
        }
    }
}

class Program
{
    static void Main()
    {
        if (Outer.Middle.Twice(4) != 8 || Outer.Middle.Inner.Ten() != 10)
        {
            throw new System.Exception("The results should be 8 and 10.");
        }
    }
}
