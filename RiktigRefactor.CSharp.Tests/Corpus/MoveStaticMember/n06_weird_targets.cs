// ATTACK 1 T1
// ATTACK 1_2 T2
// ATTACK 1_3 T3
// ATTACK 1_4 T4
// ATTACK 1_5 T5
// ATTACK 1_6 T6
// ATTACK 1_7 Outer.Inner
// ATTACK 1_8 Outer+Inner
// ATTACK 1_9 G
// ATTACK 1_10 G<int>
// ATTACK 1_11 G`1
// ATTACK 1_12 E
// ATTACK 1_13 Dl
// ATTACK 1_14 S.Nest
// ATTACK 1_15 Mm
// ATTACK 1_16 global::T1
// ATTACK 1_17 Ns.@class
// ATTACK 1_18 Ns.class
// ATTACK 1_19 T7
// ATTACK 2 Outer
// ATTACK 1_20 T8
using System;
static class S { public static string /*@1_2*//*@1_3*//*@1_4*//*@1_5*//*@1_6*//*@1_7*//*@1_8*//*@1_9*//*@1_10*//*@1_11*//*@1_12*//*@1_13*//*@1_14*//*@1_15*//*@1_16*//*@1_17*//*@1_18*//*@1_19*//*@1_20*//*@1*/Mm() => "S.Mm"; public static class Nest { public static string /*@2*/Nn() => "Nn"; } }
class T1;
struct T2;
record T3(int X);
interface T4;
record struct T5;
ref struct T6;
class T7 : IDisposable { void IDisposable.Dispose() { } }
readonly partial struct T8 { } partial struct T8 { }
class Outer { public class Inner { } }
class G<A> { }
enum E { A }
delegate void Dl();
class Mm { }
namespace Ns { class @class { } }
static class Program { static void Main() { Console.WriteLine(S.Mm()); Console.WriteLine(S.Nest.Nn()); Console.WriteLine(new T3(1)); } }
