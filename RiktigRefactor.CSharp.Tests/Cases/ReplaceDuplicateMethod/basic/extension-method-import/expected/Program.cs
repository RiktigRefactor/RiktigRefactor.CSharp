using Shop;
using Text.Helpers;

class Program
{
    static void Main()
    {
        if ("hi".Shout() != "HI!")
        {
            throw new System.Exception("wrong shout");
        }
    }
}
