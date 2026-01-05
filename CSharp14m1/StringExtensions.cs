namespace CSharp14m1;

public static class StringExtensions
{
    // public static int GetWordCount(
    //     this string str)
    // {
    //     return str.Split(' ').Length;
    // }
    extension(string str)
    {
        public int GetWordCount()
        {
            return str.Split(' ').Length;
        }
        
        public int WordCount => str.Split(' ').Length;
    }
    
    extension(string)
    {
        public static bool IsUnknown(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }
        
        public static string operator -(string input, string value) => 
            input.Replace(value, "");
    }
}