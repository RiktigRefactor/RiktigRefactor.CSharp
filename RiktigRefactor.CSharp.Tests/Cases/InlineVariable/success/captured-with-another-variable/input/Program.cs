class Program
{
    static System.Func<int> Make()
    {
        var /*|*/size = 1;
        var other = System.Environment.ProcessorCount * 0 + 2;
        return () => size + other;
    }

    static void Main()
    {
        if (Make() == Make() || Make()() != 3)
        {
            throw new System.Exception("Each delegate has its own variables.");
        }
    }
}
