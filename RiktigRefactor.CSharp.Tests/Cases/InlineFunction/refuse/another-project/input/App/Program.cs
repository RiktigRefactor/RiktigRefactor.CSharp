class Program
{
    static void Main()
    {
        var result = Helpers./*|*/Twice(4);
        if (result != 8)
        {
            throw new System.Exception($"Expected 8 but got {result}.");
        }
    }
}
