using System;

class Program
{
    int size;

    Program(int size)
    {
        Extracted(size);
    }

    private void Extracted(int size)
    {
        if (size < 0)
        {
            return;
        }

        this.size = size;
    }

    static void Main()
    {
        if (new Program(-1).size != 0 || new Program(4).size != 4)
        {
            throw new Exception("The size is wrong.");
        }
    }
}
