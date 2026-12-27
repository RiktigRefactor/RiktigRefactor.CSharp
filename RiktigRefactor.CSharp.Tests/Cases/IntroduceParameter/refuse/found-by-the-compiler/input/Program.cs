class Program
{
    class Prices : System.Collections.IEnumerable
    {
        public int Sum;

        public void Add(int price) => Sum += price * /*[*/2/*]*/;

        public System.Collections.IEnumerator GetEnumerator() => throw new System.NotSupportedException();
    }

    static void Main()
    {
        Check(new Prices { 1, 2 }.Sum, 6);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
