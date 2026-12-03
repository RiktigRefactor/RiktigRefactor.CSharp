class Program
{
    static int Seconds(int hours) => hours * (60 * /*[*/60/*]*/);

    static void Main()
    {
        if (Seconds(2) != 7200)
        {
            throw new System.Exception("Seconds(2) should be 7200.");
        }
    }
}
