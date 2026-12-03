class Program
{
    static void Main()
    {
        int total = 1;
        /*|*/total = 5;
        total++;
        if (total != 6)
        {
            throw new System.Exception("Expected 6.");
        }
    }
}
