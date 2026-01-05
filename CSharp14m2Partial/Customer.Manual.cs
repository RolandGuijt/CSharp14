namespace CSharp14m2Partial;

public partial class Customer
{
    public partial Customer(int id) => Id = id;
    
    private EventHandler? _updatedHandlers;
    partial void OnCreated()
    {
        Console.WriteLine("Created");
    }
    
    partial event EventHandler Updated
    {
        add    => _updatedHandlers += value;
        remove => _updatedHandlers -= value;
    }
}