class Program
{
    static void Main()
    {
        int a = 1;
        (int a, int b) t = ((System.Func<int, (int a, int b)>)(static (a) =>
        {
            var t = (a: a, b: 2);
            return t;
        }))(a);
        if (t.a + t.b != 3)
        {
            throw new System.Exception("The sum should be 3.");
        }
    }
}
