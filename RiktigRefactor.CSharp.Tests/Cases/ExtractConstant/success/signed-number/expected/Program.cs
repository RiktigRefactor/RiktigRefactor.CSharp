class Program
{
    private const int Reverse = -1;
    static int Flip(int value) => value * Reverse;

    static int Mirror(int value) => value * Reverse;

    static void Main()
    {
        if (Flip(4) != -4 || Mirror(-3) != 3)
        {
            throw new System.Exception("Flip(4) should be -4 and Mirror(-3) should be 3.");
        }
    }
}
