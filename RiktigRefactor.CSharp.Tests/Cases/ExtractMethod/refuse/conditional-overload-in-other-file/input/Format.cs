static class Format
{
    public static string Of(long value) => "long";
#if !DEBUG
    public static string Of(int value) => "int";
#endif
}
