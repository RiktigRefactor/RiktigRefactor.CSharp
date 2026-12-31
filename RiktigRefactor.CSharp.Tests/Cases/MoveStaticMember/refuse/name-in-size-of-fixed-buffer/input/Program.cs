using System;

unsafe struct Buffer
{
    public fixed byte Data[Limits.Size];
}

class Defaults
{
    public const int Size = 4;
}

class Limits : Defaults
{
    public new const int /*|*/Size = 3;
}

class Program
{
    static unsafe void Main()
    {
        if (sizeof(Buffer) != 3)
        {
            throw new Exception("The buffer has the size that `Limits` gives.");
        }
    }
}

class Target
{
}
