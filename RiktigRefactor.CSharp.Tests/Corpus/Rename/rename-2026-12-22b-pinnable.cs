// ATTACK a GetPinnableReference
// ATTACK b Pin
// ATTACK c GetPinnableReference
using System;
class A
{
    public int X = 1, Y = 2;
    public ref int /*@b*/GetPinnableReference() => ref X;
}
class B
{
    public int X = 3, Y = 4;
    public ref int /*@a*/Other() => ref Y;
}
class C2 { public int X = 11, Y = 12; public ref int /*@c*/Mine() => ref Y; }
static class E
{
    public static ref int GetPinnableReference(this A a) => ref a.Y;
    public static ref int GetPinnableReference(this B a) => ref a.X;
    public static ref int GetPinnableReference(this C2 a) => ref a.X;
}
unsafe class P
{
    static void Main()
    {
        fixed (int* p = new A()) Console.WriteLine(*p);
        fixed (int* p = new B()) Console.WriteLine(*p);
        fixed (int* p = new C2()) Console.WriteLine(*p);
    }
}
