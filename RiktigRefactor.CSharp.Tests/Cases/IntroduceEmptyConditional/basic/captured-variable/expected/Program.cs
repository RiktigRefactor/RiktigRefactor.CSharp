class Program
{
    static int Run()
    {
        var isDone = false;
        System.Action finish = () => isDone = true;
        finish();
        if (isDone)
        {
        }
        else
        {
        }
        return isDone ? 1 : 0;
    }

    static void Main()
    {
        Check(Run(), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
