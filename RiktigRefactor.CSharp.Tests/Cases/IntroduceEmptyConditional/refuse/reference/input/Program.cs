class Program
{
    static int Run(ref bool isNew)
    {
        /*|*/return 1;
    }

    static unsafe int RunWithNull() => Run(ref System.Runtime.CompilerServices.Unsafe.NullRef<bool>());

    static void Main()
    {
        Check(RunWithNull(), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
