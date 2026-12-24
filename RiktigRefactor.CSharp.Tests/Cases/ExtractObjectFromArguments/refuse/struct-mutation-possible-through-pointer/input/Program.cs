using System.Runtime.CompilerServices;

static class Pointers
{
    public static unsafe int* Address(this in int number) => (int*)Unsafe.AsPointer(ref Unsafe.AsRef(in number));
}

class Program
{
    static unsafe int /*|*/Set(int number)
    {
        var pointer = number.Address();
        *pointer = 9;
        return number;
    }

    static void Main()
    {
        if (Set(3) != 9)
        {
            throw new System.Exception("The parameter is changed.");
        }
    }
}
