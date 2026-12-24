class Program
{
    static System.Action Make()
    {
        int size;
        return () =>
        {
            /*|*/size = 1;
        };
    }

    static void Main()
    {
        if (Make() == Make())
        {
            throw new System.Exception("Each delegate has its own variable.");
        }
    }
}
