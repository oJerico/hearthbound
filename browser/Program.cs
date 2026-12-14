using System.Runtime.InteropServices.JavaScript;
using Hearthbound.Sim;

public static partial class Program
{
    public static void Main() { }

    // The simulation returns a long. Preserve its full range as a JavaScript BigInt.
    [JSExport]
    [return: JSMarshalAs<JSType.BigInt>]
    public static long SumTo(int last) => Smoke.SumTo(last);
}
