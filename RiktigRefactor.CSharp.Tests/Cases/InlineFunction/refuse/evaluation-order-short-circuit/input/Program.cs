class Program
{
    static bool IsPositive(int value) => value > 0;

    static void Main()
    {
        var number = 0;
        var result = number != 0 && /*|*/IsPositive(number);
        if (result)
        {
            throw new System.Exception("Expected false.");
        }
    }
}
