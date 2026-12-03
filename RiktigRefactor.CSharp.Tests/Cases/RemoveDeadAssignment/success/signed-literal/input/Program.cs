class Program
{
    static int Compute(int n)
    {
        int offset = 0;
        /*|*/offset = -1;
        return n;
    }

    static void Main()
    {
        if (Compute(7) != 7)
        {
            throw new System.Exception("Expected 7.");
        }
    }
}
