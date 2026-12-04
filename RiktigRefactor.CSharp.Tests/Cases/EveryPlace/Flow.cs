using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

class Log : IDisposable
{
    readonly string name;

    public Log(string name)
    {
        this.name = name;
        Console.WriteLine("open " + name);
    }

    public void Dispose() => Console.WriteLine("close " + name);
}

class Button
{
    public event Action<int> Clicked;

    int clicks;

    void Count(int amount) => clicks += amount;

    public int Run()
    {
        Clicked += Count;
        Clicked += amount => clicks += amount * 10;
        Clicked(2);
        Clicked -= Count;
        Clicked(3);
        return clicks;
    }
}

class Program
{
    static int calls;

    static bool Check(bool result)
    {
        calls++;
        return result;
    }

    static int Parse(string text)
    {
        var attempts = 0;
        var result = -1;
        while (true)
        {
            attempts++;
            try
            {
                result = attempts;
                result += int.Parse(text);
                break;
            }
            catch (FormatException) when (attempts < 3)
            {
                text = text.Substring(1);
                Console.WriteLine("retry " + result);
            }
            finally
            {
                Console.WriteLine("attempt " + attempts + " " + result);
            }
        }

        return result;
    }

    static IEnumerable<int> Odd(int limit)
    {
        var first = true;
        for (var number = 1; number < limit; number += 2)
        {
            if (first)
            {
                first = false;
                Console.WriteLine("first");
            }

            yield return number;
        }
    }

    static async Task<int> AddAsync(int left, int right)
    {
        var sum = left;
        await Task.Yield();
        sum += right;
        using (new Log("async"))
        {
            await Task.Delay(1);
            sum *= 2;
        }

        return sum;
    }

    static string Walk(int[][] grid)
    {
        var visited = 0;
        var largest = int.MinValue;
        string path = "";
        for (var row = 0; row < grid.Length; row++)
        {
            for (var column = 0; column < grid[row].Length; column++)
            {
                var cell = grid[row][column];
                if (cell < 0)
                {
                    goto found;
                }

                visited++;
                if (cell > largest)
                {
                    largest = cell;
                    path += row + "/" + column + " ";
                }
            }
        }

    found:
        return path + visited + " " + largest;
    }

    static async Task Main()
    {
        Console.WriteLine(Check(false) && Check(true) || Check(true));
        Console.WriteLine(calls + " " + (Check(true) ? calls++ : --calls) + " " + calls);
        Console.WriteLine(Parse("ab4"));
        Console.WriteLine(Odd(8).Sum() + " " + Odd(6).Count());
        Console.WriteLine(await AddAsync(1, await AddAsync(2, 3)));
        Console.WriteLine(Walk(new[] { new[] { 1, 5 }, new[] { 2, 7, 3 }, new[] { -1, 9 } }));
        Console.WriteLine(new Button().Run());

        using var log = new Log("main");
        var actions = new List<Action>();
        for (var index = 0; index < 3; index++)
        {
            var copy = index * index;
            actions.Add(() => Console.Write(copy + index + " "));
        }

        actions.ForEach(action => action());
        Console.WriteLine();

        var total = 0;
        void Add(int amount)
        {
            total += amount;
        }

        Add(3);
        Add(4);
        var writer = new StringWriter();
        lock (writer)
        {
            writer.Write(total);
            writer.Write('!');
        }

        Console.WriteLine(writer);
        string text = calls > 100 ? null : "text";
        Console.WriteLine(text?.Length.ToString() ?? "none");
        switch (text)
        {
            case "other":
                Console.WriteLine("other");
                break;
            case { Length: var length } when length > total:
                Console.WriteLine("long");
                break;
            default:
                total++;
                Console.WriteLine("default " + total);
                break;
        }
    }
}
