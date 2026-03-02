using PicoGK;
using System.Numerics;

try
{
    PicoGK.Library.Go(0.1f, App.BuildObjects);
}
catch (Exception e)
{
    Console.WriteLine(e.ToString());
}

class App
{
    public static void BuildObjects()
    {
        // Your PicoGK code goes here
    }
}
