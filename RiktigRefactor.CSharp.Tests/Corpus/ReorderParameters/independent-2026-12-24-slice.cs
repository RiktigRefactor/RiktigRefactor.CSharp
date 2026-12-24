// ATTACK a length,start
using System;
class Buf
{
    public int Length => 10;
    public int this[int i] => i;
    public string /*@a*/Slice(int start, int length) => start + ".." + length;
}
class P
{
    static void Main()
    {
        var b = new Buf();
        Console.WriteLine(b[1..4]);
        Console.WriteLine(b is [_, .. var rest] ? rest : "no");
    }
}
