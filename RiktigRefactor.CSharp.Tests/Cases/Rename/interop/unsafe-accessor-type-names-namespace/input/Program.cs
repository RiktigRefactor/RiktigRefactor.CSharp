using System;

using System.Runtime.CompilerServices;

namespace /*|*/Util
{
    class Hidden
    {
        static int Secret() => 42;
    }
}

class Program
{
    [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "Secret")]
    static extern int Call([UnsafeAccessorType("Util.Hidden")] object? none);

    static void Main() => Console.WriteLine(Call(null));
}
