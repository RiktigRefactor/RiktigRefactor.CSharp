static class Calc
{
    private static int /*keep:|*/Add(int a, int b) => a + b;

    public static int Three() => Add(1, 2);
}

static class Other
{
    public static int /*|*/Sum(int a, int b) => a + b;
}

class Program
{
    static void Main()
    {
        if (Other.Sum(1, 2) != 3 || Calc.Three() != 3)
        {
            throw new System.Exception("wrong sum");
        }
    }
}
