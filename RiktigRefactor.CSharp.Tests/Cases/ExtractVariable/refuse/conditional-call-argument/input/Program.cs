class Program
{
    static int calls;

    static int Next() => ++calls;

    static void Main()
    {
        Audit.Record(/*[*/Next()/*]*/);
        if (calls != 0)
        {
            throw new System.Exception("AUDIT is not defined, so Next is not called.");
        }
    }
}
