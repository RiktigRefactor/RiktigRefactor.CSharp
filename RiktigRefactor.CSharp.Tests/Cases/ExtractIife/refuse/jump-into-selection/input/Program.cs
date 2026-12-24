class Program
{
    static int Count()
    {
        var count = 0;
        goto Second;

        /*[*/count += 10;
    Second:
        count++;/*]*/
        return count;
    }

    static void Main()
    {
        if (Count() != 1)
        {
            throw new System.Exception("The result is not what it was.");
        }
    }
}
