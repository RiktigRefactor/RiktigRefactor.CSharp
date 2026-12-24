using System;

ref struct Writer
{
    ref int target;

    public Writer(ref int target) => this.target = ref target;

    public int Write() => ++target;
}

class Holder
{
    readonly int number = 1;

    public Holder() => Use(new Writer(ref number));

    static string Join(int first, int second) => first + "," + second;

    void Use(Writer writer)
    {
        var text = Join(number, /*[*/writer.Write()/*]*/);
        if (text != "1,2")
        {
            throw new Exception("Got " + text);
        }
    }
}

class Program
{
    static void Main() => new Holder();
}
