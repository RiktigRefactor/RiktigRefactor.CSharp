class Program
{
    static int _last;

    static void Main()
    {
        int big = int.MaxValue;
        try
        {
            /*[*/checked
            {
                _last = big + 1;
            }/*]*/

            throw new System.Exception($"The sum should overflow but is {_last}.");
        }
        catch (System.OverflowException)
        {
        }
    }
}
