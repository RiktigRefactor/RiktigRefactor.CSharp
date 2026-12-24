using System;

class Counter
{
    int count;

    event Action Changed;

    public int Run()
    {
        /*|*/for (var pass = 0; pass < 2; pass++)
        {
            Action handler = () => count++;
            Changed -= handler;
            Changed += handler;
        }

        Changed();
        return count;
    }
}

class Program
{
    static void Main()
    {
        var count = new Counter().Run();
        if (count != 1)
        {
            throw new Exception("count " + count);
        }
    }
}
