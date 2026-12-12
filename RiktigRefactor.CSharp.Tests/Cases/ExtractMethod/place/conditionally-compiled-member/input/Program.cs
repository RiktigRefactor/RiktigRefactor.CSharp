#define FAST
class Program
{
#if FAST
    static int Twice(int value) => /*[*/value * 2/*]*/;
#endif

    static void Main()
    {
        if (Twice(4) != 8)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
