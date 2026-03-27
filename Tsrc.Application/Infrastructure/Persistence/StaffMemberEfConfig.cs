using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tsrc.Application.Domain;

namespace Tsrc.Application.Infrastructure.Persistence;

internal sealed class StaffMemberEfConfig
    : IEntityTypeConfiguration<StaffMember>
{
    public void Configure(EntityTypeBuilder<StaffMember> builder)
    {
        builder
            .ToTable("staff_members");

        builder
            .HasKey(e => e.Id);

        builder
            .Property(e => e.Id)
            .ValueGeneratedOnAdd();

        builder
            .Property(e => e.Name)
            .HasMaxLength(255)
            .IsRequired();
    }
}