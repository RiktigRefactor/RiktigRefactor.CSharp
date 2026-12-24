class Program
{
    static void Main()
    {
        var three = 3;
        if (three * /*[*/2/*]*/ != 6)
        {
            throw new System.Exception("3 times 2 is 6.");
        }

#if OTHER
        int Factor = 3;
#endif
    }
}
