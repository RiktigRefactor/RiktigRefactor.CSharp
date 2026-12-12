class Program
{
    static void Main()
    {
        int @class = 2;
        @class = Extracted(@class);
        if (@class != 42)
        {
            throw new System.Exception($"Expected 42 but got {@class}.");
        }
    }

    private static int Extracted(int @class)
    {
        @class *= 21;
        return @class;
    }
}
