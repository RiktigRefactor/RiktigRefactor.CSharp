class Program
{
    private const int Width = 80;
    class Screen
    {
        public int Columns() => Width;
    }

    class Printer
    {
        public int Characters(int rows) => rows * Width;
    }

    static void Main()
    {
        if (new Screen().Columns() != 80 || new Printer().Characters(2) != 160)
        {
            throw new System.Exception("Screen should have 80 columns and Printer 160 characters for 2 rows.");
        }
    }
}
