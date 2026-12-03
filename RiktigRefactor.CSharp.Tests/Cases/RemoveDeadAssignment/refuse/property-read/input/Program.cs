class Program
{
    static int reads;

    static int Counter
    {
        get
        {
            reads++;
            return reads;
        }
    }

    static void Main()
    {
        int /*|*/ignored = Counter;
        if (reads != 1)
        {
            throw new System.Exception("Expected the getter to run once.");
        }
    }
}
