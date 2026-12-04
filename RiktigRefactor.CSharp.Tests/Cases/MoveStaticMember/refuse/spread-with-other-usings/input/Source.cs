using First;
using Model;

namespace App
{
    public static class Source
    {
        public static int /*|*/Use(Bag bag)
        {
            int[] values = [.. bag];
            return values[0];
        }
    }
}
