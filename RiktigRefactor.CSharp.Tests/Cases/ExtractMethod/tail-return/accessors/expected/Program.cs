using System;

class Program
{
    int size;

    int Size
    {
        get => size;
        set
        {
            Extracted(value);
        }
    }

    private void Extracted(int value)
    {
        if (value < 0)
        {
            return;
        }

        size = value;
    }

    static void Main()
    {
        var program = new Program { Size = 4 };
        program.Size = -1;
        if (program.Size != 4)
        {
            throw new Exception("The size is wrong.");
        }
    }
}
