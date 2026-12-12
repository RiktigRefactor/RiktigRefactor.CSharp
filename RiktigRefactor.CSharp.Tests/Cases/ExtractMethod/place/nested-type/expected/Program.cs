class Outer
{
    public class Inner
    {
        public int Twice(int value)
        {
            return Extracted(value);
        }

        private static int Extracted(int value) => value * 2;
    }
}

class Program
{
    static void Main()
    {
        if (new Outer.Inner().Twice(4) != 8)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
