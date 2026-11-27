namespace LFCSistemaOS.Domain.Entities;

public sealed class Customer : Entity
{
    public Customer(string name, string? phone, string? email)
    {
        Name = name;
        Phone = phone;
        Email = email;
    }

    private Customer() { }

    public string Name { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string? Email { get; private set; }
}
