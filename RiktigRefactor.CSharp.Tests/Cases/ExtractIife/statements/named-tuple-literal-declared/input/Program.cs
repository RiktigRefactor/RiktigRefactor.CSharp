class Program
{
    static void Main()
    {
        int a = 1;
        /*[*/var t = (a: a, b: 2);/*]*/
        if (t.a + t.b != 3)
        {
            throw new System.Exception("The sum should be 3.");
        }
    }
}
