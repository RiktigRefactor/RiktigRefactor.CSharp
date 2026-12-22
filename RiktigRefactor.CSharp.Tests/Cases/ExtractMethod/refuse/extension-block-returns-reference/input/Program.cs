using System;

static class Referring
{
    extension(in int number)
    {
        public ref readonly int AsReference() => ref number;
    }
}

class Program
{
    static void Main()
    {
        var count = 1;
        ref readonly var alias = ref count.AsReference();
        /*[*/count = 5;/*]*/
        if (alias != 5)
            throw new Exception("alias is " + alias);
    }
}
