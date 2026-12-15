using System;

class Program
{
    static void Main()
    {
        var product = 1;
        for (var i = 1; i <= 4; i++)
            product = Extracted(product, i);

        if (product != 24)
        {
            throw new Exception($"The product of 1 to 4 should be 24, but is {product}.");
        }
    }

    private static int Extracted(int product, int i)
    {
        product *= i;
        return product;
    }
}
