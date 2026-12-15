using System;

class Program
{
    static void Main()
    {
        object boxed = 5;
        int result = 0;
        if (result == 0)
            result = Extracted(result, boxed);
        if (result != 5)
        {
            throw new Exception("The pattern should have unboxed 5.");
        }
    }

    private static int Extracted(int result, object boxed)
    {
        result = boxed is int unboxed ? unboxed : -1;
        return result;
    }
}
