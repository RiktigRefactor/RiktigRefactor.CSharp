static class Maths
{
    public static long /*keep:|*/Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);

    public static long /*|*/Product(int k) => k <= 1 ? 1 : k * Product(k - 1);
}

class Program
{
    static void Main()
    {
        if (Maths.Product(5) != 120 || Maths.Factorial(4) != 24)
        {
            throw new System.Exception("wrong factorial");
        }
    }
}
