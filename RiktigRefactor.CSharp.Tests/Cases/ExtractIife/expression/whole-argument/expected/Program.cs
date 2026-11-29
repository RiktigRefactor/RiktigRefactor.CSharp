class Program
{
    static void Main()
    {
        var a = 2;
        var b = 3;
        var larger = System.Math.Max(((System.Func<int, int, int>)(static (a, b) => a + b))(a, b), 1);
        if (larger != 5)
        {
            throw new System.Exception($"Got {larger}.");
        }
    }
}
