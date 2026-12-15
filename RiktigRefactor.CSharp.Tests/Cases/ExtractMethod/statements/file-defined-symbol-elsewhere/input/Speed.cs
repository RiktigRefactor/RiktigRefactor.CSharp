#define FAST
static class Speed
{
#if FAST
    public static int Value() => 2;
#else
    public static long Value() => 1;
#endif
}
