using System;
using System.Collections.Generic;

struct Counter
{
    public int Count;

    public Counter(int count) => Count = count;

    public int Increment() => ++Count;

    public readonly int Doubled => Count * 2;

    public int Next => ++Count;

    public void Deconstruct(out int count, out bool even)
    {
        Count++;
        count = Count;
        even = Count % 2 == 0;
    }

    public static Counter operator +(Counter left, int right) => new(left.Count + right);

    public static implicit operator int(Counter counter) => counter.Count;
}

struct Range
{
    public int Start;
    public int End;
    public int Reads;

    public IEnumerator<int> GetEnumerator()
    {
        Reads++;
        return Values(Start, End);
    }

    static IEnumerator<int> Values(int start, int end)
    {
        for (var value = start; value < end; value++)
        {
            yield return value;
        }
    }
}

class Holder
{
    readonly Counter fixedCounter;
    Counter counter;
    static int created;

    public Holder()
    {
        created++;
        fixedCounter = new Counter(10);
        fixedCounter.Increment();
        var next = fixedCounter.Next;
        Console.WriteLine("constructed " + fixedCounter.Count + " " + next);
    }

    public int Fixed()
    {
        var first = fixedCounter.Increment();
        return first + fixedCounter.Count;
    }

    public int Changing()
    {
        counter.Increment();
        counter += 5;
        ref var alias = ref counter;
        alias.Count *= 2;
        return counter;
    }

    public static int Created => created;
}

class Program
{
    static int Fill(Span<int> values, int start)
    {
        var position = 0;
        for (; position < values.Length; position++)
        {
            values[position] = start;
            start += position;
        }

        return start;
    }

    static void Swap(ref int left, ref int right)
    {
        var old = left;
        left = right;
        right = old;
    }

    static void Main()
    {
        var counter = new Counter(1);
        var copy = counter;
        copy.Increment();
        Console.WriteLine(counter.Count + " " + copy.Count);
        Console.WriteLine(counter.Doubled + " " + counter.Next + " " + counter.Count);
        if (counter is { Next: 3 })
        {
            Console.WriteLine("three " + counter.Count);
        }

        var (count, even) = counter;
        Console.WriteLine(count + " " + even + " " + counter.Count);
        Console.WriteLine(counter is (5, _) ? "five" : "other");
        Console.WriteLine(counter.Count);

        var range = new Range { Start = 2, End = 5 };
        var product = 1;
        foreach (var value in range)
        {
            product *= value;
        }

        Console.WriteLine(product + " " + range.Reads);

        var holder = new Holder();
        Console.WriteLine(holder.Fixed() + " " + holder.Fixed());
        Console.WriteLine(holder.Changing() + " " + holder.Changing());
        Console.WriteLine(Holder.Created);

        var left = 1;
        var right = 2;
        Swap(ref left, ref right);
        Console.WriteLine(left + " " + right);

        var numbers = new int[5];
        var end = Fill(numbers.AsSpan(1..4), 7);
        Console.WriteLine(string.Join(",", numbers) + " " + end);
        numbers[^1] += 3;
        numbers[left - 2]++;
        Console.WriteLine(numbers[^1] + " " + numbers[0]);

        int? maybe = null;
        maybe ??= numbers[1];
        maybe += 1;
        Console.WriteLine(maybe.Value + " " + (maybe > 5) + " " + maybe.GetValueOrDefault());

        byte small = 250;
        unchecked
        {
            small += 10;
        }

        var big = int.MaxValue;
        try
        {
            big = checked(big + small);
        }
        catch (OverflowException)
        {
            big = -1;
        }

        Console.WriteLine(small + " " + big);
    }
}
