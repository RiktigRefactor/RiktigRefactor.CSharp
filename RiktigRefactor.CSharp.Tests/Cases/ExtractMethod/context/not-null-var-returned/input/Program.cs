using System.Text;

class Program
{
    static void Main()
    {
        /*[*/var builder = new StringBuilder();
        builder.Append("a");/*]*/
        builder.Append("b");
        if (builder.ToString() != "ab")
        {
            throw new System.Exception("The builder should hold ab.");
        }
    }
}
