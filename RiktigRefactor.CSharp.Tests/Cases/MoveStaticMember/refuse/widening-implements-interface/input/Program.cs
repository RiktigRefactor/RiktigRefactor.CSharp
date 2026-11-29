if (INamed.Via<Pricing>() != "default" || Order.Read() != "own")
{
    throw new System.Exception("wrong name");
}
