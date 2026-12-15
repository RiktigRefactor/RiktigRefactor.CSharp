using System.Text;

class Program
{
    static void Main()
    {
        StringBuilder? builder = ((System.Func<StringBuilder>)(static () =>
        {
            var builder = new StringBuilder();
            builder.Append("a");
            return builder;
        }))();
        builder.Append("b");
        if (builder.ToString() != "ab")
        {
            throw new System.Exception("The builder should hold ab.");
        }
    }
}
