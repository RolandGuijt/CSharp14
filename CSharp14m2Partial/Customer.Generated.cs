namespace CSharp14m2Partial;

public partial class Customer
{
    public partial Customer(int id);
    
    public int Id { get; }
    
    partial void OnCreated();

    partial event EventHandler Updated;

    public void Create()
    {
        OnCreated();
    }
}