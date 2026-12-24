static class Names
{
    public static string /*keep:|*/Label() => nameof(Label);

    public static string /*|*/Tag() => nameof(Tag);
}

class Program
{
    static void Main()
    {
        if (Names.Tag() != "Tag" || Names.Label() != "Label")
        {
            throw new System.Exception("wrong name");
        }
    }
}
