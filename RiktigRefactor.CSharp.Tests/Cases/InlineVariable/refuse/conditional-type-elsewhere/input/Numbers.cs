static class Numbers
{
#if !DEBUG
    public static long Big() => 2000000000;
#else
    public static int Big() => 2000000000;
#endif

    public static long Wide() => Numbers.Big();
}
