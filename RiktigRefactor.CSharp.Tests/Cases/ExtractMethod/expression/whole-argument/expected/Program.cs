class Program
{
    static void Main()
    {
        var a = 2;
        var b = 3;
        var larger = System.Math.Max(Extracted(a, b), 1);
        if (larger != 5)
        {
            throw new System.Exception($"Got {larger}.");
        }
    }

    private static int Extracted(int a, int b) => a + b;
}
