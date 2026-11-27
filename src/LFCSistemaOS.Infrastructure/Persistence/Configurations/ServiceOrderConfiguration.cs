using LFCSistemaOS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LFCSistemaOS.Infrastructure.Persistence.Configurations;

public sealed class ServiceOrderConfiguration : IEntityTypeConfiguration<ServiceOrder>
{
    public void Configure(EntityTypeBuilder<ServiceOrder> builder)
    {
        builder.ToTable("ServiceOrders");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Number).HasMaxLength(30).IsRequired();
        builder.Property(x => x.ReportedProblem).HasMaxLength(2000).IsRequired();
        builder.Property(x => x.Diagnosis).HasMaxLength(2000);
        builder.Property(x => x.TechnicianNotes).HasMaxLength(2000);
        builder.Property(x => x.EstimatedCost).HasPrecision(18, 2);
        builder.HasIndex(x => x.Number).IsUnique();
        builder.HasOne<Customer>().WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Device>().WithMany().HasForeignKey(x => x.DeviceId).OnDelete(DeleteBehavior.Restrict);
    }
}
