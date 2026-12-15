class Program
{
    static void Main()
    {
        int count = 0;
        System.Console.WriteLine(count);
        /*[*/count = 5;/*]*/
        Audit.Record(count);
        if (Audit.Count != 0)
        {
            throw new System.Exception("AUDIT is not defined, so the call is left out.");
        }
    }
}
