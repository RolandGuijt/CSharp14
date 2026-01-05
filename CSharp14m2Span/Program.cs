int[] numbers = [1, 2, 3, 4, 5];

ProcessSpan(numbers);              // int[] -> Span<int>
ProcessReadOnly(numbers);          // int[] -> ReadOnlySpan<int>

PrintChars("Hello world!");

ShowObjects(["one", "two", "three"]);
ShowObjects([new Person { Name = "Bob" }, new Person { Name = "Alice" }]);

Span<int> middle = numbers[1..3];

return;

void ProcessSpan(Span<int> data) { /* ... */ }
void ProcessReadOnly(ReadOnlySpan<int> data) { /* ... */ }

void PrintChars(ReadOnlySpan<char> chars)
{
    foreach (var c in chars)
        Console.Write(c);
}

void ShowObjects(ReadOnlySpan<object> values)
{
    foreach (var v in values)
        Console.WriteLine(v);
}