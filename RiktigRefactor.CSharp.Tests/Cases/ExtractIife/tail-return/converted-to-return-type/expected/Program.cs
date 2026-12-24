using System;

class Program
{
    static long Widen(int number, bool asLetter)
    {
        return ((Func<bool, int, long>)(static (asLetter, number) =>
        {
            if (asLetter)
            {
                return 'a';
            }

            return number;
        }))(asLetter, number);
    }

    static void Main()
    {
        object boxed = Widen(7, false);
        if (boxed is not 7L || Widen(7, true) != 97)
        {
            throw new Exception($"The value should be a long, but is {boxed.GetType()}.");
        }
    }
}
