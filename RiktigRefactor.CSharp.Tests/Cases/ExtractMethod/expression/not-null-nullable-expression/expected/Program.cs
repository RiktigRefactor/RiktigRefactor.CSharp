using System.Text;

class Program
{
    static void Main()
    {
        var first = new StringBuilder("a");
        var second = new StringBuilder("b");
        var useFirst = first.Length > 0;
        var picked = Extracted(useFirst, first, second);
        if (picked.Append("c").ToString() != "ac")
        {
            throw new System.Exception("The first builder should be picked.");
        }
    }

    private static StringBuilder Extracted(bool useFirst, StringBuilder first, StringBuilder second) => useFirst ? first : second;
}
