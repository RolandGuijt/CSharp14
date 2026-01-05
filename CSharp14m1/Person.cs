namespace CSharp14m1;

public class Person
{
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