class Program
{
    static void Main()
    {
        int total = 1;
        /*|*/total = 5;
        total += 2;
        if (total != 7)
        {
            throw new System.Exception("Expected 7.");
        }
    }
}
