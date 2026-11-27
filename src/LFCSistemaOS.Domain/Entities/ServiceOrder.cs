namespace LFCSistemaOS.Domain.Entities;

public enum ServiceOrderStatus
{
    Open,
    Diagnosing,
    AwaitingApproval,
    Approved,
    InProgress,
    Completed,
    Delivered,
    Cancelled
}

public sealed class ServiceOrder : Entity
{
    public ServiceOrder(Guid customerId, Guid deviceId, string reportedProblem)
    {
        CustomerId = customerId;
        DeviceId = deviceId;
        ReportedProblem = reportedProblem;
        Status = ServiceOrderStatus.Open;
        Number = $"OS-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
    }

    private ServiceOrder() { }

    public string Number { get; private set; } = string.Empty;
    public Guid CustomerId { get; private set; }
    public Guid DeviceId { get; private set; }
    public string ReportedProblem { get; private set; } = string.Empty;
    public string? Diagnosis { get; private set; }
    public string? TechnicianNotes { get; private set; }
    public decimal EstimatedCost { get; private set; }
    public ServiceOrderStatus Status { get; private set; }

    public void UpdateDiagnosis(string diagnosis, decimal estimatedCost)
    {
        Diagnosis = diagnosis;
        EstimatedCost = estimatedCost;
        Status = ServiceOrderStatus.AwaitingApproval;
    }

    public void ChangeStatus(ServiceOrderStatus status) => Status = status;
}
