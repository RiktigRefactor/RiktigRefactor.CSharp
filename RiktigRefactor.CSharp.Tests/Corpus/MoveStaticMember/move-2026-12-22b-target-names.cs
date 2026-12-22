// ATTACK t0 int
// ATTACK t1 System.String
// ATTACK t2 string
// ATTACK t3 Q[]
// ATTACK t4 Q?
// ATTACK t5 Q.
// ATTACK t6 global::Q
// ATTACK t7 .Q
// ATTACK t8 (int,int)
// ATTACK t9 System.ValueTuple
// ATTACK t10 Al
// ATTACK t11 T
// ATTACK t12 N
// ATTACK t13 E
// ATTACK t14 Del
// ATTACK t15 I
// ATTACK t16 Outer+Q
// ATTACK t17 dynamic
// ATTACK t18 var
// ATTACK t19 Q..R
// ATTACK t20 Q<
// ATTACK t21 Q>
// ATTACK t22 @Q
// ATTACK t23 Q.Q
// ATTACK t24 N.Q.
// ATTACK t25 N..NQ
// ATTACK t26 N.NQ
// ATTACK t27 System.Console
// ATTACK t28 object
// ATTACK t29 void
// ATTACK t30 Rec
// ATTACK t31 RS
// ATTACK t32 St
// ATTACK t33 P
// ATTACK t34 P.Inner
// ATTACK t35 Q.Deep.Deeper
// ATTACK t36 q
// ATTACK t37 Ｑ
// ATTACK t38 Q́
// ATTACK t39 nint
// ATTACK t40 System.Int32
// ATTACK t41 Prog
// ATTACK t42 Anon
// ATTACK t43 Q*
// ATTACK t44 delegate*<int>
// ATTACK t45 N.N
// ATTACK t46 global::N.NQ
// ATTACK t47 ::Q
// ATTACK t48 Q::R
// ATTACK t49 N::NQ
// ATTACK t50 Al.Inner
// ATTACK t51 System
// ATTACK t52 System.Collections.Generic.List<int>
// ATTACK t53 Abs
// ATTACK t54 Sealed
// ATTACK t55 Attr
// ATTACK t56 Exc
// ATTACK t57 Q,Q
// ATTACK t58 Q;
// ATTACK t59 Q//x
// ATTACK t60 Q/**/
// ATTACK t61 \u0051
// ATTACK t62 Enum
// ATTACK t63 ValueType
// ATTACK t64 Object
// ATTACK t65 RecS
// ATTACK t66 ROS
using System;
using Al = Q;
namespace N { public class NQ { } }
enum E { A }
delegate void Del();
interface I { }
class Outer { public class Q { } }
record Rec(int X);
record struct RecS(int X);
ref struct RS { }
readonly struct ROS { }
struct St { }
abstract class Abs { }
sealed class Sealed { }
class Attr : Attribute { }
class Exc : Exception { }
class Q { public class Deep { public class Deeper { } } public class Inner { } }
class Gen<T> { }
class P
{
    public class Inner { }
    public static int /*@t0*/M0(int x) => x + 0;
    public static int /*@t1*/M1(int x) => x + 1;
    public static int /*@t2*/M2(int x) => x + 2;
    public static int /*@t3*/M3(int x) => x + 3;
    public static int /*@t4*/M4(int x) => x + 4;
    public static int /*@t5*/M5(int x) => x + 5;
    public static int /*@t6*/M6(int x) => x + 6;
    public static int /*@t7*/M7(int x) => x + 7;
    public static int /*@t8*/M8(int x) => x + 8;
    public static int /*@t9*/M9(int x) => x + 9;
    public static int /*@t10*/M10(int x) => x + 10;
    public static int /*@t11*/M11(int x) => x + 11;
    public static int /*@t12*/M12(int x) => x + 12;
    public static int /*@t13*/M13(int x) => x + 13;
    public static int /*@t14*/M14(int x) => x + 14;
    public static int /*@t15*/M15(int x) => x + 15;
    public static int /*@t16*/M16(int x) => x + 16;
    public static int /*@t17*/M17(int x) => x + 17;
    public static int /*@t18*/M18(int x) => x + 18;
    public static int /*@t19*/M19(int x) => x + 19;
    public static int /*@t20*/M20(int x) => x + 20;
    public static int /*@t21*/M21(int x) => x + 21;
    public static int /*@t22*/M22(int x) => x + 22;
    public static int /*@t23*/M23(int x) => x + 23;
    public static int /*@t24*/M24(int x) => x + 24;
    public static int /*@t25*/M25(int x) => x + 25;
    public static int /*@t26*/M26(int x) => x + 26;
    public static int /*@t27*/M27(int x) => x + 27;
    public static int /*@t28*/M28(int x) => x + 28;
    public static int /*@t29*/M29(int x) => x + 29;
    public static int /*@t30*/M30(int x) => x + 30;
    public static int /*@t31*/M31(int x) => x + 31;
    public static int /*@t32*/M32(int x) => x + 32;
    public static int /*@t33*/M33(int x) => x + 33;
    public static int /*@t34*/M34(int x) => x + 34;
    public static int /*@t35*/M35(int x) => x + 35;
    public static int /*@t36*/M36(int x) => x + 36;
    public static int /*@t37*/M37(int x) => x + 37;
    public static int /*@t38*/M38(int x) => x + 38;
    public static int /*@t39*/M39(int x) => x + 39;
    public static int /*@t40*/M40(int x) => x + 40;
    public static int /*@t41*/M41(int x) => x + 41;
    public static int /*@t42*/M42(int x) => x + 42;
    public static int /*@t43*/M43(int x) => x + 43;
    public static int /*@t44*/M44(int x) => x + 44;
    public static int /*@t45*/M45(int x) => x + 45;
    public static int /*@t46*/M46(int x) => x + 46;
    public static int /*@t47*/M47(int x) => x + 47;
    public static int /*@t48*/M48(int x) => x + 48;
    public static int /*@t49*/M49(int x) => x + 49;
    public static int /*@t50*/M50(int x) => x + 50;
    public static int /*@t51*/M51(int x) => x + 51;
    public static int /*@t52*/M52(int x) => x + 52;
    public static int /*@t53*/M53(int x) => x + 53;
    public static int /*@t54*/M54(int x) => x + 54;
    public static int /*@t55*/M55(int x) => x + 55;
    public static int /*@t56*/M56(int x) => x + 56;
    public static int /*@t57*/M57(int x) => x + 57;
    public static int /*@t58*/M58(int x) => x + 58;
    public static int /*@t59*/M59(int x) => x + 59;
    public static int /*@t60*/M60(int x) => x + 60;
    public static int /*@t61*/M61(int x) => x + 61;
    public static int /*@t62*/M62(int x) => x + 62;
    public static int /*@t63*/M63(int x) => x + 63;
    public static int /*@t64*/M64(int x) => x + 64;
    public static int /*@t65*/M65(int x) => x + 65;
    public static int /*@t66*/M66(int x) => x + 66;
}
class Prog { static void Main() { Console.WriteLine(P.M0(0) + P.M1(0) + P.M2(0) + P.M3(0) + P.M4(0) + P.M5(0) + P.M6(0) + P.M7(0) + P.M8(0) + P.M9(0) + P.M10(0) + P.M11(0) + P.M12(0) + P.M13(0) + P.M14(0) + P.M15(0) + P.M16(0) + P.M17(0) + P.M18(0) + P.M19(0) + P.M20(0) + P.M21(0) + P.M22(0) + P.M23(0) + P.M24(0) + P.M25(0) + P.M26(0) + P.M27(0) + P.M28(0) + P.M29(0) + P.M30(0) + P.M31(0) + P.M32(0) + P.M33(0) + P.M34(0) + P.M35(0) + P.M36(0) + P.M37(0) + P.M38(0) + P.M39(0) + P.M40(0) + P.M41(0) + P.M42(0) + P.M43(0) + P.M44(0) + P.M45(0) + P.M46(0) + P.M47(0) + P.M48(0) + P.M49(0) + P.M50(0) + P.M51(0) + P.M52(0) + P.M53(0) + P.M54(0) + P.M55(0) + P.M56(0) + P.M57(0) + P.M58(0) + P.M59(0) + P.M60(0) + P.M61(0) + P.M62(0) + P.M63(0) + P.M64(0) + P.M65(0) + P.M66(0)); } }
