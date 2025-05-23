using System.Numerics;

namespace ProjektowanieObiektowe;

public static class TupleHelper
{
    public static (T, T) Subtract<T>(this (T, T) a, (T, T) b) where T : INumber<T>
        => (a.Item1 - b.Item1, a.Item2 - b.Item2);

    public static (T, T) Negate<T>(this (T, T) a) where T : INumber<T>
        => (-a.Item1, -a.Item2);
    
    public static (T, T) Absolute<T>(this (T, T) a) where T : INumber<T>
        => (a.Item1.CompareTo(0) >= 0 ? a.Item1 : -a.Item1, a.Item2.CompareTo(0) >= 0 ? a.Item2 : -a.Item2);
}