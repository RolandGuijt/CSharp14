
TryParse<int> parse = (text, out result) => 
    int.TryParse(text, out result);

Concat<string> concat1 = (string s, params string[] items) => 
    string.Concat(items);


internal delegate bool TryParse<T>(string text, out T result);
internal delegate T Concat<T>(string name, params T[] items);

