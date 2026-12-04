using First;
using Model;

namespace App.Inner
{
    public static class Source
    {
        public static int Use(Bag bag)
        {
            unsafe
            {
                fixed (int* pointer = bag)
                {
                    return *pointer;
                }
            }
        }
    }
}
