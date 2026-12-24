using System.Linq;

class Program
{
    static void Main()
    {
        var count = new[] { 1, 2, 3 }.Count(number => number >= 2);
        if (count != 2)
        {
            throw new System.Exception("Two numbers are at least 2.");
        }
    }
}
