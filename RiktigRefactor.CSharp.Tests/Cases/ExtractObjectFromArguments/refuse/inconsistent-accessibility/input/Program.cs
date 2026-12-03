class Program
{
    class Secret
    {
        public int Value = 4;
    }

    static int /*|*/Reveal(Secret secret, int extra)
    {
        return secret.Value + extra;
    }

    static void Main()
    {
        Check(Reveal(new Secret(), 1), 5);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
