using System;
using System.Linq;

[AttributeUsage(AttributeTargets.Method)]
class CasesFromAttribute(string memberName) : Attribute
{
    public string MemberName => memberName;
}

class PriceTests
{
    public static int[] /*|*/Prices() => [1, 2, 3];

    [CasesFrom(nameof(Prices))]
    public static void IsPositive(int price) => Console.WriteLine(price > 0);
}

class TestData
{
}

class Program
{
    static void Main()
    {
        foreach (var test in typeof(PriceTests).GetMethods())
        {
            foreach (var attribute in test.GetCustomAttributes(false).OfType<CasesFromAttribute>())
            {
                var cases = (int[])typeof(PriceTests).GetMethod(attribute.MemberName)!.Invoke(null, null)!;
                foreach (var value in cases)
                {
                    test.Invoke(null, [value]);
                }
            }
        }
    }
}
