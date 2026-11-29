static class Maths
{
    public static long Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);
}

class Program
{
    static void Main()
    {
        if (Maths.Factorial(5) != 120 || Maths.Factorial(4) != 24)
        {
            throw new System.Exception("wrong factorial");
        }
    }
}
