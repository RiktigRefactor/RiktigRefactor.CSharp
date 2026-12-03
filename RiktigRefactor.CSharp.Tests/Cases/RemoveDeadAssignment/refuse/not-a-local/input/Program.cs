class Program
{
    static int field;

    static void Main()
    {
        /*|*/field = 5;
        if (field != 5)
        {
            throw new System.Exception("Expected 5.");
        }
    }
}
