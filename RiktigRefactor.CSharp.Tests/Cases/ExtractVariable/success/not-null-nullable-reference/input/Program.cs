using System.Text;

class Program
{
    static void Main()
    {
        var first = new StringBuilder("a");
        var second = new StringBuilder("b");
        var useFirst = first.Length > 0;
        if ((/*[*/useFirst ? first : second/*]*/).Append("c").ToString() != "ac")
        {
            throw new System.Exception("The first builder should be picked.");
        }
    }
}
