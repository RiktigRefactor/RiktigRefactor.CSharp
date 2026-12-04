using First;
using Model;

namespace App.Inner
{
    public static class Source
    {
        public static int Use(Bag bag)
        {
            int[] values = [.. bag];
            return values[0];
        }
    }
}
