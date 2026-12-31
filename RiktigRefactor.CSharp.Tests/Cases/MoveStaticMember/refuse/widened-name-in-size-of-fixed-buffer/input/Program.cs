using System;

unsafe class Outer
{
    const int Size = 5;

    class Inner : Program
    {
        public struct Buffer
        {
            public fixed byte Data[Size];
        }
    }

    public static int SizeOfBuffer() => sizeof(Inner.Buffer);
}

class Program
{
    const int Size = 9;

    public static int /*|*/Twice() => Size * 2;

    static void Main()
    {
        if (Outer.SizeOfBuffer() != 5 || Twice() != 18)
        {
            throw new Exception("The buffer has the size that `Outer` gives.");
        }
    }
}

class Target
{
}
