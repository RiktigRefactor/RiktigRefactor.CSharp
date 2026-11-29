using Shop;

class Program
{
    static void Main()
    {
        if ("hi".Yell() != "HI!")
        {
            throw new System.Exception("wrong shout");
        }
    }
}
