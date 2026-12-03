class Program
{
    static int count;

    static int Pick(bool flag)
    {
        if (flag)
        {
            count = 1;
        }
        else
        {
            count = 2;
        }
        return /*|*/count;
    }

    static void Main()
    {
        Pick(true);
        if (count != 1)
        {
            throw new System.Exception($"Expected the field to hold 1 but it holds {count}.");
        }
    }
}
