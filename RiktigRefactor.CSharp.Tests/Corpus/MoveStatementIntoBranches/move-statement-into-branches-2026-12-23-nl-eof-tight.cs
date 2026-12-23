// ATTACK a -
class P{static void Main(){int k=System.Environment.ProcessorCount>0?1:0;if(k==1)
{
System.Console.WriteLine("t");
}
else
{
System.Console.WriteLine("e");
}
/*@a*/System.Console.WriteLine("s");}}