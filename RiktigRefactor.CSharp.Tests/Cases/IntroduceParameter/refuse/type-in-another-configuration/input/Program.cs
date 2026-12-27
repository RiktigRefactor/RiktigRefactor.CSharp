class Program
{
    #if FAST
    const long Rate = 3;
    #else
    const int Rate = 3;
    #endif

    static int Total() => (int)/*[*/Rate/*]*/;

    static void Main()
    {
        Check(Total(), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
