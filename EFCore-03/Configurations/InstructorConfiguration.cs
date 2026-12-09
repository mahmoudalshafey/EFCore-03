using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EFCore_03.Models;

namespace EFCore_03.Configurations
{
    public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(i => i.FullName)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(i => i.Email)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.HasIndex(i => i.Email)
                   .IsUnique();

            builder.Property(i => i.Bio)
                   .HasMaxLength(1000);

            builder.Property(i => i.JoinedDate)
                   .IsRequired();
        }
    }
}
