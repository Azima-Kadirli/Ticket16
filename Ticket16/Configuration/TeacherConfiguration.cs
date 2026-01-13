using Microsoft.EntityFrameworkCore;
using Ticket16.Models;

namespace Ticket16.Configuration
{
    public class TeacherConfiguration : IEntityTypeConfiguration<Trainer>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
            builder.Property(x=>x.Description).IsRequired().HasMaxLength(100);
            builder.HasOne(x=>x.Category).WithMany(x=>x.Trainers).HasForeignKey(x=>x.CategoryId).HasPrincipalKey(x=>x.Id).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
