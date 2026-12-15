class Program
{
    static void Main()
    {
        int count = 3;
        int total = 0;
        /*[*/Audit.Record(count);
        total += count;/*]*/
        if (total != 3)
        {
            throw new System.Exception("The total should be 3.");
        }
    }
}
