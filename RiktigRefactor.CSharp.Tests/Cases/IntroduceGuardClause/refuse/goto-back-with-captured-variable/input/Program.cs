using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var texts = new List<System.Func<int>>();
        var count = 0;
        again:
        count++;
        /*|*/if (count < 4)
        {
            var current = count;
            texts.Add(() => current);
            if (count < 3)
            {
                goto again;
            }

            if (texts[0]() != 1)
            {
                throw new System.Exception("Each run of the body has a variable of its own.");
            }
        }
    }
}
