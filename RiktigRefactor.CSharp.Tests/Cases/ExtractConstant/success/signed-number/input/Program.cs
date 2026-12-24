class Program
{
    static int Flip(int value) => value * /*[*/-1/*]*/;

    static int Mirror(int value) => value * /*additionalOccurrences:[*/-1/*additionalOccurrences:]*/;

    static void Main()
    {
        if (Flip(4) != -4 || Mirror(-3) != 3)
        {
            throw new System.Exception("Flip(4) should be -4 and Mirror(-3) should be 3.");
        }
    }
}
