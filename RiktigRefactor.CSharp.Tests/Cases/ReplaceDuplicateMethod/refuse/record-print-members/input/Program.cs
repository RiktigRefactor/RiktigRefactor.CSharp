using System.Text;

sealed record Item(int Count)
{
    private bool /*|*/PrintMembers(StringBuilder builder)
    {
        builder.Append("hidden");
        return true;
    }

    private bool /*keep:|*/Describe(StringBuilder builder)
    {
        builder.Append("hidden");
        return true;
    }

    public string Shown() => Describe(new StringBuilder()).ToString();
}

class Program
{
    static void Main()
    {
        var text = new Item(3).ToString();
        if (text != "Item { hidden }")
        {
            throw new System.Exception(text);
        }
    }
}
