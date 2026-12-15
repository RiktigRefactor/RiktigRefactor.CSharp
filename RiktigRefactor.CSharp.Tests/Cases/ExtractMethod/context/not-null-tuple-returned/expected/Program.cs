using System.Text;

class Program
{
    static void Main()
    {
        (StringBuilder? builder, int count) = Extracted();
        builder.Append(count);
        if (builder.ToString() != "a1")
        {
            throw new System.Exception("The builder should hold a1.");
        }
    }

    private static (StringBuilder, int) Extracted()
    {
        var builder = new StringBuilder("a");
        var count = builder.Length;
        return (builder, count);
    }
}
