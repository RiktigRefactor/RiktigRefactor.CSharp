using System;

[AttributeUsage(AttributeTargets.Class)]
class /*|*/MarkAttribute : Attribute;

#if DEBUG
[Mark]
#endif
class Program
{
    static void Main() => Console.WriteLine(typeof(Program).GetCustomAttributesData().Count > 10);
}
