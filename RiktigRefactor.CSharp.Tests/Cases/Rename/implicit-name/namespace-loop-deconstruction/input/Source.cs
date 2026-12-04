using First;
using Model;

namespace App.Inner
{
    public static class Source
    {
        public static int Use(Bag bag)
        {
            var sum = 0;
            foreach (var (left, right) in new[] { bag })
            {
                sum += left + right;
            }

            return sum;
        }
    }
}
