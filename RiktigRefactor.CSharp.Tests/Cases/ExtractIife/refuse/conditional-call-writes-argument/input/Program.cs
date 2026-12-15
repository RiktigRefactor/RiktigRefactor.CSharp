class Program
{
    static void Main()
    {
        int count = 0;
        /*[*/Audit.Record(count++);/*]*/
        if (count != 0)
        {
            throw new System.Exception("AUDIT is not defined, so the call and its argument are left out.");
        }
    }
}
