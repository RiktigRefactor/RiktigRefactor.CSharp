class Program
{
    class Counter
    {
        int _count;

        public bool Add()
        {
            _count++;
            return _count > /*[*/3/*]*/;
        }
    }

    static void Main()
    {
        var counter = new Counter();
        var results = new bool[5];
        for (var index = 0; index < 5; index++)
        {
            results[index] = counter.Add();
        }

        if (results[2] || !results[3])
        {
            throw new System.Exception("The counter should pass its limit on the fourth call.");
        }
    }
}
