using System;

class Program
{
    static string Describe(int count, string unit)
    {
        if (count == 0)
        {
            return "none";
        }

        return Extracted(count, unit);
    }

    private static string Extracted(int count, string unit)
    {
        if (count == 1)
        {
            return "one " + unit;
        }

        return count + " " + unit + "s";
    }

    static void Main()
    {
        if (Describe(0, "box") != "none" || Describe(1, "box") != "one box" || Describe(3, "box") != "3 boxs")
        {
            throw new Exception("A description is wrong.");
        }
    }
}
