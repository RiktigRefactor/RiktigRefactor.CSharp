class Program
{
    static double Half(int value) => value / 2;

    static void Main()
    {
        var inverse = 1 / /*|*/Half(1);
        if (!double.IsPositiveInfinity(inverse))
        {
            throw new System.Exception($"Expected infinity but got {inverse}.");
        }
    }
}
