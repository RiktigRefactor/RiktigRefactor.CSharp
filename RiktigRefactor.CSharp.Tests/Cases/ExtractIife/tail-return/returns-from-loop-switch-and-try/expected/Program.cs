using System;

class Program
{
    static string log = "";

    static int Find(int[] numbers, int wanted)
    {
        return ((Func<int[], int, int>)(static (numbers, wanted) =>
        {
            foreach (var number in numbers)
            {
                try
                {
                    switch (number - wanted)
                    {
                        case 0:
                            return number * 10;
                        case 1:
                            break;
                        default:
                            continue;
                    }
                }
                finally
                {
                    log += number;
                }

                return -1;
            }

            throw new InvalidOperationException("not found");
        }))(numbers, wanted);
    }

    static void Main()
    {
        var found = Find([9, 4, 5], 4);
        var next = Find([5, 4], 4);
        if (found != 40 || next != -1 || log != "945")
        {
            throw new Exception($"{found} {next} {log}");
        }
    }
}
