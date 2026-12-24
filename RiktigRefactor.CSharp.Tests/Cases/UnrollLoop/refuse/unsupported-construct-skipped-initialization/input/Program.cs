using System.Runtime.CompilerServices;

class Program
{
    static void Main()
    {
        var last = 0;
        /*|*/for (var i = 0; i < 3; i++)
        {
            Unsafe.SkipInit(out int left);
            if (i == 0)
            {
                left = 42;
            }

            last = left;
        }

        if (last != 42)
        {
            throw new System.Exception("The variable keeps its storage.");
        }
    }
}
