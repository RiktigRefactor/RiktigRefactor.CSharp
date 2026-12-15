class Program
{
    static void Main()
    {
        int a = 1;
        (int a, int b) t = Extracted(a);
        if (t.a + t.b != 3)
        {
            throw new System.Exception("The sum should be 3.");
        }
    }

    private static (int a, int b) Extracted(int a)
    {
        var t = (a: a, b: 2);
        return t;
    }
}
