class Program
{
    class Counter
    {
        private const int Limit = 3;
        int _count;

        public bool Add()
        {
            _count++;
            return _count > Limit;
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
