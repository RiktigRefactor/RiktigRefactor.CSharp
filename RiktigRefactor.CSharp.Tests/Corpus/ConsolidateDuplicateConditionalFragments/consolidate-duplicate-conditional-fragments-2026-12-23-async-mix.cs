// ATTACK g -
// ATTACK h -
// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
class P
{
    static void T(object? o) => Console.WriteLine(o);

    static async IAsyncEnumerable<int> It(bool c)
    {
        int x = 0;
        /*@g*/if (c)
        {
            await Task.Yield();
            yield return ++x;
        }
        else
        {
            yield return 100;
            yield return ++x;
        }
        /*@h*/if (c)
        {
            x++;
            yield break;
        }
        else
        {
            await Task.Yield();
            yield break;
        }
    }
    static void Main()
    {
        Run(true).GetAwaiter().GetResult(); Run(false).GetAwaiter().GetResult();
    }
    static async Task Run(bool c)
    {

        int x = 0;
        try
        {
            /*@a*/if (c)
            {
                x++;
                throw new Exception("e");
            }
            else
            {
                await Task.Yield();
                throw new Exception("e");
            }
        }
        catch (Exception e)
        {
            /*@b*/if (c)
            {
                x++;
                await Task.Delay(1);
            }
            else
            {
                T(e.Message);
                await Task.Delay(1);
            }
        }
        finally
        {
            /*@d*/if (c)
            {
                x++;
                await Task.Yield();
            }
            else
            {
                x--;
                await Task.Yield();
            }
        }
        var sem = new System.Threading.SemaphoreSlim(1);
        /*@e*/if (c)
        {
            await sem.WaitAsync();
            sem.Release();
        }
        else
        {
            sem.Wait();
            sem.Release();
        }
        Func<Task<int>> f = async () =>
        {
            /*@f*/if (c)
            {
                await Task.Yield();
                return x;
            }
            else
            {
                x += 10;
                return x;
            }
        };
        T(await f());
        await foreach (var v in It(c)) T(v);
    }
}
