static class Platform
{
#if NET8_0_OR_GREATER
    public static string Name() => "net8";
#else
    public static string Name() => "other";
#endif
}
