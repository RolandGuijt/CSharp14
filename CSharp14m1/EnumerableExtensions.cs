using System.Numerics;

namespace CSharp14m1;

public static class EnumerableExtensions
{
    extension<T>(IEnumerable<T> col)
        where T : INumber<T>
    {
        public bool IsEmpty => !col.Any();
    }
}