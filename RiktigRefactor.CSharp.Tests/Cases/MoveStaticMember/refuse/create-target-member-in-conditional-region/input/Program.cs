System.Console.WriteLine("start");
#if !LEGACY
if (Order.Tax(8) != 2)
{
    throw new System.Exception("wrong tax");
}
#endif
