
void Create(Person? person)
{
    var result = person?.Name;

    person?.Name = "John";

    person?.Age += 1;
}

var counter = new Counter { Count = 0 };
++counter;         
counter += 23;   
Console.WriteLine(counter.Count);  // 24

var name = nameof(List<>);

public class Counter
{
    public int Count { get; set; }
    
    public void operator ++()
    {
        Count++;
    }
    
    public void operator +=(int value)
    {
        Count += value;
    }
}



