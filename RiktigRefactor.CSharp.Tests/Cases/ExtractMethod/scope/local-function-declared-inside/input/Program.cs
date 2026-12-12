class Program
{
    static void Main()
    {
        var input = 4;
        /*[*/static int Twice(int value) => value * 2;
        var result = Twice(input) + 1;/*]*/
        if (result != 9)
        {
            throw new System.Exception("The result should be 9.");
        }
    }
}
