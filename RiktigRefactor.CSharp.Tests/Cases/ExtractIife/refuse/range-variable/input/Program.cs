using System.Linq;

class Program
{
    static int Sum(int[] numbers) => (from number in numbers let twice = number * 2 select /*[*/number + twice/*]*/).Sum();

    static void Main()
    {
        if (Sum([1, 2]) != 9)
        {
            throw new System.Exception("The result is not what it was.");
        }
    }
}
