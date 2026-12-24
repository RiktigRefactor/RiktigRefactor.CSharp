class Program
{
    static System.Action Make()
    {
        var /*|*/size = 1;
        return () => System.Console.Write(size);
    }

    static void Main()
    {
        if (Make() == Make())
        {
            throw new System.Exception("Each delegate has its own variable.");
        }
    }
}
