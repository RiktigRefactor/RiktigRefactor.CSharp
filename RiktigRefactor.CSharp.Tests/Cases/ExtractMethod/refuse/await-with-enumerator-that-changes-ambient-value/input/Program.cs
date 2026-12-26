using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static readonly AsyncLocal<int> depth = new AsyncLocal<int>();

    class Item : IDisposable
    {
        public void Dispose() => depth.Value = 7;

        public override string ToString() => (depth.Value = 7).ToString();

        public void Deconstruct(out int a, out int b) => a = b = depth.Value = 7;

        public IEnumerator<int> GetEnumerator()
        {
            depth.Value = 7;
            return new List<int>().GetEnumerator();
        }
    }

    static async Task<int> Run()
    {
        var item = new Item();
        /*[*/foreach (var element in item)
        {
            _ = element;
        }
        await Task.Yield();/*]*/
        return depth.Value;
    }

    static void Main()
    {
        Check(Run().GetAwaiter().GetResult(), 7);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
