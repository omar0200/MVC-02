namespace MVC_01.FluentConfigurations;
using Microsoft.EntityFrameworkCore;    
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_01.Models;

public class planConfg : IEntityTypeConfiguration<Models.Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.Property( p => p.Name).HasColumnType("nvarchar(100)").HasMaxLength(30);
        builder.Property(p => p.Description).HasColumnType("nvarchar(200)").HasMaxLength(30);
        builder.Property(p => p.Price).HasColumnType("decimal(18,2)"); 
        builder.Property(p => p.CreatedAt).HasDefaultValueSql("GETDATE()");
        builder.ToTable(TB =>
        {
            TB.HasCheckConstraint("PlanDuraionCheck ", "DurationDays Between 1 and 365");
        });

    }
}

