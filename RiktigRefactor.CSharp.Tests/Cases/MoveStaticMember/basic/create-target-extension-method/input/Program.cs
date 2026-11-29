namespace Shop;

public static class Program
{
    public static void Main()
    {
        if ("hi".Shout() != "HI!")
        {
            throw new System.Exception("wrong shout");
        }
    }
}
