using System;

class Program
{
    static ref int Larger(int[] numbers)
    {
        /*[*/if (numbers[0] > numbers[1])
        {
            return ref numbers[0];
        }

        return ref numbers[1];/*]*/
    }

    static void Main()
    {
        int[] numbers = [1, 2];
        Larger(numbers) = 5;
        if (numbers[1] != 5)
        {
            throw new Exception("The larger number should change.");
        }
    }
}
