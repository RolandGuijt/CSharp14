using System.Net;

public class Person
{
    public int Age { get; set; }
    public string Name
    {
        get;
        set
        {
            if (!string.IsNullOrWhiteSpace(field))
                field = value;
        }
    } = "";
}