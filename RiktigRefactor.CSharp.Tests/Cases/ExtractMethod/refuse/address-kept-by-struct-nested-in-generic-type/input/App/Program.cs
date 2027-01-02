using System;

struct Counter
{
    static unsafe Counter* saved;
    public int Count;

    public override unsafe string ToString()
    {
        fixed (Counter* self = &this)
            saved = self;
        return "counter";
    }

    public static unsafe void SetThroughPointer() => saved->Count = 99;
}

class Program
{
    static void Main()
    {
        var slot = new Shelf<Counter>.Slot();
        Console.WriteLine(slot.ToString());
        /*[*/Counter.SetThroughPointer();
        int count = slot.Item.Count;/*]*/
        Console.WriteLine(count);
        if (count != 99)
            throw new Exception("write through pointer not seen: " + count);
    }
}
