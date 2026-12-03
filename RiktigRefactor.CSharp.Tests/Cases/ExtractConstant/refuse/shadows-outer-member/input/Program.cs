class Program
{
    const int Limit = 100;

    class Checker
    {
        public bool Over(int value) => value > /*[*/10/*]*/;

        public int Cap() => Limit;
    }

    static void Main()
    {
        var checker = new Checker();
        if (!checker.Over(11) || checker.Cap() != 100)
        {
            throw new System.Exception("Over(11) should be true and Cap should be 100.");
        }
    }
}
