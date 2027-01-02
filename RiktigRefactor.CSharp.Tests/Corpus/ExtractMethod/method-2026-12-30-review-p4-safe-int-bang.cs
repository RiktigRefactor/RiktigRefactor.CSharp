// ATTACK a Extracted
using System;
class Program
{
    static void Main()
    {
        var x = 1;
        ref int r = ref x!;
        var h = new H(ref r);
        /*[a*/
        h.Set();
        Console.WriteLine(x);
        /*]a*/
    }
}
ref struct H
{
    ref int _r;
    public H(ref int r) { _r = ref r; }
    public void Set() => _r = 99;
}
