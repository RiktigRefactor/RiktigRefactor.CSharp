class Program
{
    static int Sum(int first, int /*|*/number)
    {
        return first + number;
    }

    static void Main()
    {
        var result = Sum(1,
#pragma warning disable CS0168
            3);
        if (result != 4)
        {
            throw new System.Exception("1 plus 3 is 4.");
        }
    }
}
