using my_cat;
using System;
public static class Program
{
    public static int Main(string[] args)
    {
        return App.Run(args, Console.In, Console.Out, Console.Error);
    }
}