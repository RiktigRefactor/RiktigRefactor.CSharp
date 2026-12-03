class Program
{
    static void Main()
    {
        var shared = 0;
        Pick(true);
        if (shared != 1)
        {
            throw new System.Exception($"Expected the outer variable to hold 1 but it holds {shared}.");
        }

        int Pick(bool flag)
        {
            if (flag)
            {
                shared = 1;
            }
            else
            {
                shared = 2;
            }
            return /*|*/shared;
        }
    }
}
