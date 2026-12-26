using System;

class Program
{
    struct Counter
    {
        int count;

        public int Next() => ++this.count;
    }

    class Holder
    {
        public Counter Counter { get; set; }
    }

    static void Main()
    {
        var holder = new Holder();
        Check(/*[*/holder.Counter/*]*/.Next(), 1);
        Check(holder.Counter.Next(), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
