using System;
using System.Collections.Generic;
using System.Linq;

interface IPriced
{
    decimal Price { get; }

    decimal Discounted(int percent) => Price * (100 - percent) / 100;
}

record Item(string Name, decimal Price, int Quantity) : IPriced
{
    public decimal Total => Price * Quantity;
}

abstract class Rule
{
    protected int applied;

    public int Applied => applied;

    public abstract bool Matches(Item item);

    public virtual decimal Apply(Item item, decimal total)
    {
        applied++;
        return total;
    }
}

class BulkRule : Rule
{
    readonly int minimum;

    public BulkRule(int minimum) => this.minimum = minimum;

    public override bool Matches(Item item) => item.Quantity >= minimum;

    public override decimal Apply(Item item, decimal total)
    {
        var before = base.Apply(item, total);
        return before - before / 10;
    }
}

class NameRule(string prefix) : Rule
{
    public override bool Matches(Item item) => item.Name.StartsWith(prefix, StringComparison.Ordinal);

    public override decimal Apply(Item item, decimal total) => base.Apply(item, ((IPriced)item).Discounted(50) * item.Quantity);
}

static class Report
{
    static int lines;

    public static int Lines => lines;

    public static void Line(string text)
    {
        lines++;
        Console.WriteLine(lines + ": " + text);
    }
}

class Program
{
    static readonly List<Rule> Rules = new() { new BulkRule(3), new NameRule("b") };

    static decimal Sum(IEnumerable<Item> items, out int skipped)
    {
        decimal sum = 0;
        skipped = 0;
        decimal last = 0;
        foreach (var item in items)
        {
            if (item.Quantity == 0)
            {
                skipped++;
                continue;
            }

            var total = item.Total;
            foreach (var rule in Rules)
            {
                if (rule.Matches(item))
                {
                    total = rule.Apply(item, total);
                }
            }

            sum += total;
            last = sum;
            Report.Line(item.Name + " " + total.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
        }

        return last;
    }

    static string Classify(object value) => value switch
    {
        null => "nothing",
        int number when number > 10 => "large",
        int number => "small " + number,
        Item { Quantity: > 2 } item => "many " + item.Name,
        Item(var name, _, 0) => "no " + name,
        Item item => "some " + item.Name,
        string { Length: 0 } => "empty",
        _ => "other",
    };

    static int Main()
    {
        var items = new List<Item> { new("apple", 1.5m, 4), new("banana", 2m, 2), new("cherry", 3m, 0), new("bread", 4m, 3) };
        var sum = Sum(items, out var skipped);
        Report.Line("sum " + sum.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + ", skipped " + skipped);

        foreach (var value in new object[] { 5, 50, items[0], items[2], items[1], "", "x" })
        {
            Report.Line(Classify(value));
        }

        var groups = from item in items
                     let first = item.Name[0]
                     where item.Quantity > 0
                     orderby first descending, item.Price
                     group item by first;
        foreach (var group in groups)
        {
            Report.Line(group.Key + ": " + string.Join(", ", group.Select(item => item.Name)));
        }

        var cheaper = items[0] with { Price = 1m };
        Report.Line((cheaper == items[0]) + " " + cheaper.Total);
        var (title, price, quantity) = cheaper;
        Report.Line($"{title} {price} {quantity,3} {(quantity > 3 ? "enough" : "few")}");
        Report.Line(string.Join(" ", Rules.Select(rule => rule.Applied)));
        return Report.Lines;
    }
}
