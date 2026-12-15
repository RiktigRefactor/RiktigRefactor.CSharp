class Program
{
    static int calls;

    static int Next() => ++calls;

    static void Main()
    {
        var /*|*/next = Next();
        Audit.Record(next);
        if (calls != 1)
        {
            throw new System.Exception("Next is called once, although AUDIT is not defined.");
        }
    }
}
