class Outer
{
    static int _rate = 2;

    public class Inner
    {
        public int Scale(int value)
        {
            return Extracted(value);
        }

        private static int Extracted(int value) => value * _rate;
    }
}

class Program
{
    static void Main()
    {
        if (new Outer.Inner().Scale(4) != 8)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
