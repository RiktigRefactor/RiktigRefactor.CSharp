class Program
{
    static int Twice(int size) => size * 2;

    static void Main()
    {
        var doubled = /*|*/Twice(4);
        Check(doubled, 8);
        var method = typeof(Program).GetMethod("Twice", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Check((int)method.Invoke(null, new object[] { 4 }), 8);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
