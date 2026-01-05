namespace CSharp14m1;

public static class GenericExtensions
{
    // extension<T>(IEnumerable<T> source)
    // {
    //     public IEnumerable<T> Append<TArg>(IEnumerable<TArg> second, 
    //         Func<TArg, T> converter)
    //     {
    //         foreach(var item in source)
    //         {
    //             yield return item;
    //         }
    //         foreach (var item in second)
    //         {
    //             yield return converter(item);
    //         }
    //     }
    //     
    //     public IEnumerable<T> Prepend<TArg>(IEnumerable<TArg> second, 
    //         Func<TArg, T> converter)
    //     {
    //         foreach (var item in second)
    //         {
    //             yield return converter(item);
    //         }
    //         foreach (var item in source)
    //         {
    //             yield return item;
    //         }
    //     }
    // } 
    

    public static IEnumerable<T1> Append<T1, T2>(this IEnumerable<T1> source, 
        IEnumerable<T2> second, Func<T2, T1> converter)
    {
        foreach (var item in source)
        {
            yield return item;
        }
        foreach (var item in second)
        {
            yield return converter(item);
        }
    }
    
    public static IEnumerable<T1> Prepend<T1, T2>(this IEnumerable<T1> source, 
        IEnumerable<T2> second, Func<T2, T1> converter)
    {
        foreach (var item in second)
        {
            yield return converter(item);
        }
        foreach (var item in source)
        {
            yield return item;
        }
    }
}