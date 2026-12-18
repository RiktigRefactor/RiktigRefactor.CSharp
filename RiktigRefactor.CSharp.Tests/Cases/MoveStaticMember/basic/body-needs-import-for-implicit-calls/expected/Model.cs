using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace App
{
    public class Box
    {
        public Box(int value) => Value = value;

        public int Value { get; }
    }

    public class Crate
    {
    }

    public class Bag : IEnumerable
    {
        public int Total { get; set; }

        public IEnumerator GetEnumerator() => throw new NotSupportedException();
    }
}

namespace Queries
{
    public static class BoxQueries
    {
        public static App.Box Select(this App.Box box, Func<int, int> selector) => new App.Box(selector(box.Value));
    }
}

namespace Loops
{
    public static class BoxLoops
    {
        public static IEnumerator<int> GetEnumerator(this App.Box box) => new List<int> { box.Value, 10 }.GetEnumerator();
    }
}

namespace Awaiting
{
    public static class BoxAwaiting
    {
        public static TaskAwaiter<int> GetAwaiter(this App.Box box) => Task.FromResult(box.Value + 20).GetAwaiter();
    }
}

namespace Deconstruction
{
    public static class BoxDeconstruction
    {
        public static void Deconstruct(this App.Box box, out int left, out int right) => (left, right) = (box.Value + 30, box.Value + 40);
    }
}

namespace Patterns
{
    public static class CratePatterns
    {
        public static void Deconstruct(this App.Crate crate, out int first, out int second) => (first, second) = (4, 5);
    }
}

namespace Initializers
{
    public static class BagInitializers
    {
        public static void Add(this App.Bag bag, int value) => bag.Total += value + 1;
    }
}
