namespace LFCSistemaOS.Domain.Entities;

public sealed class Device : Entity
{
    public Device(Guid customerId, string brand, string model, string? imei, string? serialNumber)
    {
        CustomerId = customerId;
        Brand = brand;
        Model = model;
        Imei = imei;
        SerialNumber = serialNumber;
    }

    private Device() { }

    public Guid CustomerId { get; private set; }
    public string Brand { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;
    public string? Imei { get; private set; }
    public string? SerialNumber { get; private set; }
}
