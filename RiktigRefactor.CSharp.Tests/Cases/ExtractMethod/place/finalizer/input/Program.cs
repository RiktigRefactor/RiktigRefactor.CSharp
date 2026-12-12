class Resource
{
    public static int Released;

    ~Resource()
    {
        var count = 1;
        Released += /*[*/count * 1/*]*/;
    }
}

class Program
{
    static void Main()
    {
        if (Resource.Released != 0)
        {
            throw new System.Exception("Nothing should be released yet.");
        }
    }
}
