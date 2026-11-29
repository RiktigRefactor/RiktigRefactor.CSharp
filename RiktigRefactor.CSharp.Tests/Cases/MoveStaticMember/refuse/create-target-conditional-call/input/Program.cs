if (Order.Tax(8) != 2 || Log.Calls != 1)
{
    throw new System.Exception("wrong tax, or the call to Log.Count was compiled away");
}
