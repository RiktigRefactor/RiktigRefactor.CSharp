class Program
{
    static int calls;

    static int Next()
    {
        calls++;
        return calls;
    }

    static void Main()
    {
        int ignored = 0;
        /*|*/ignored = Next();
        if (calls != 1)
        {
            throw new System.Exception("Expected Next to run once.");
        }
    }
}
