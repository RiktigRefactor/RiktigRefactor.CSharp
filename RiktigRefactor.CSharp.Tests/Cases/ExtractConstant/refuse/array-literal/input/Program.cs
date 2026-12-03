class Program
{
    static int[] Primes() => /*[*/new[] { 2, 3, 5 }/*]*/;

    static void Main()
    {
        if (Primes().Length != 3)
        {
            throw new System.Exception("Primes should have 3 items.");
        }
    }
}
