class Program
{
    struct Flag
    {
        public static int Converted;

        public static implicit operator bool(Flag flag) => ++Converted > 0;
    }

    static int Run(Flag flag)
    {
        /*|*/return Flag.Converted;
    }

    static void Main()
    {
        Check(Run(default), 0);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
