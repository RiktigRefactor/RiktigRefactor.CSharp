using First;
using Model;

namespace App.Inner
{
    public static class Source
    {
        public static int Use(Bag bag)
        {
            return (bag, 1) == (bag, 1) ? 1 : 2;
        }
    }
}
