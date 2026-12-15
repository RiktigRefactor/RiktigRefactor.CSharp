class Program
{
    static void Main()
    {
        var sum = /*[*/Numbers.Big() + 1/*]*/;
        if (unchecked(sum + sum) != -294967294)
        {
            throw new System.Exception("Without DEBUG, the sum is an int and wraps around.");
        }
    }
}
