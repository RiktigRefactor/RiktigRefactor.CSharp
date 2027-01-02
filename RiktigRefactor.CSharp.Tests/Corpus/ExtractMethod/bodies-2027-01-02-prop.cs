// ATTACK a Extracted
using System;

struct Dial
{
    public int Reading;
}

static class Dials
{
    extension(ref Dial dial)
    {
        public int Start
        {
            set
            {
                dial.Reading = value;
                Kept.Keep(in dial.Reading);
            }
        }
    }
}

static unsafe class Kept
{
    static int* pointer;

    public static int Keep(in int number)
    {
        fixed (int* address = &number)
            pointer = address;
        return 0;
    }

    public static void SetThroughPointer()
    {
        if (*pointer == 1)
            *pointer = 99;
    }
}

class Program
{
    static int ReadAfterChange(in Dial dial)
    {
        Kept.SetThroughPointer();
        return dial.Reading;
    }

    static void Main()
    {
        int seen = ReadAfterChange(/*[a*/new Dial { Start = 1 }/*]a*/);
        Console.WriteLine(seen);
        if (seen != 99)
            throw new Exception("write through pointer not seen: " + seen);
    }
}
