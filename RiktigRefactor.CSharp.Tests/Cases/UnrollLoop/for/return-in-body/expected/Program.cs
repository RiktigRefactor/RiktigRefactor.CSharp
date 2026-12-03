using System;

class Program
{
    static int FirstOver(int limit)
    {
        {
            int i = 1;
            {
                if (i > limit)
                {
                    return i;
                }
            }
            i = 5;
            {
                if (i > limit)
                {
                    return i;
                }
            }
            i = 9;
            {
                if (i > limit)
                {
                    return i;
                }
            }
        }

        return -1;
    }

    static void Main()
    {
        if (FirstOver(3) != 5)
        {
            throw new Exception($"Expected 5.");
        }
        if (FirstOver(20) != -1)
        {
            throw new Exception($"Expected -1.");
        }
    }
}
