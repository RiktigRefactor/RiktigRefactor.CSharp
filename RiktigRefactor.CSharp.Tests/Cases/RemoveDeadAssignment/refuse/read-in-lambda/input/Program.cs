class Program
{
    static void Main()
    {
        int total = 1;
        System.Func<int> read = () => total;
        /*|*/total = 5;
        if (read() != 5)
        {
            throw new System.Exception("Expected 5.");
        }
    }
}
