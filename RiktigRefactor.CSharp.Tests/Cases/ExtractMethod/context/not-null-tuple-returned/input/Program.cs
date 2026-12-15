using System.Text;

class Program
{
    static void Main()
    {
        /*[*/var builder = new StringBuilder("a");
        var count = builder.Length;/*]*/
        builder.Append(count);
        if (builder.ToString() != "a1")
        {
            throw new System.Exception("The builder should hold a1.");
        }
    }
}
