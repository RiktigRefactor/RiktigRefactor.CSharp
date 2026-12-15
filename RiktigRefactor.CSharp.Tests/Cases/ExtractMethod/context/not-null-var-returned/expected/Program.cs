using System.Text;

class Program
{
    static void Main()
    {
        StringBuilder? builder = Extracted();
        builder.Append("b");
        if (builder.ToString() != "ab")
        {
            throw new System.Exception("The builder should hold ab.");
        }
    }

    private static StringBuilder Extracted()
    {
        var builder = new StringBuilder();
        builder.Append("a");
        return builder;
    }
}
