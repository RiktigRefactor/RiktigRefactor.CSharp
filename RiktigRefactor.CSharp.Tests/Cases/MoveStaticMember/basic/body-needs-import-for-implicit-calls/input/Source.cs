using System.Threading.Tasks;
using Awaiting;
using Deconstruction;
using Initializers;
using Loops;
using Patterns;
using Queries;

namespace App
{
    public static class Source
    {
        public static async Task<string> /*|*/Describe(Box box, Crate crate)
        {
            var queried = from value in box select value * 2;
            var looped = 0;
            foreach (var value in box)
            {
                looped += value;
            }

            var awaited = await box;
            var (left, right) = box;
            var matched = crate is (4, var second) ? second : 0;
            var bag = new Bag { 7 };
            return $"{queried.Value} {looped} {awaited} {left} {right} {matched} {bag.Total}";
        }
    }
}
