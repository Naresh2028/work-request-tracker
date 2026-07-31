using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Work_Request_Tracker.Domain.Entities;

namespace Work_Request_Tracker.Infrastructure.Persistance.Configurations
{
    public class WorkRequestConfiguration : IEntityTypeConfiguration<WorkRequest>
    {
        public void Configure(EntityTypeBuilder<WorkRequest> builder) 
        {
            builder.ToTable("EntityTypeBuilders");

            builder.HasKey("WorkRequestId");

            builder.Property("Title")
                    .IsRequired()
                    .HasMaxLength(100);

            builder.Property("Description")
                    .IsRequired()
                    .HasMaxLength(120);

            builder.Property("DueDate")
                    .IsRequired();

            builder.Property("CreatedDate")
                    .IsRequired();

            builder.Property("Priority")
                    .HasConversion<string>()
                    .IsRequired();

            builder.Property("Status")
                    .HasConversion<string>()
                    .IsRequired();

            builder.HasOne(c => c.Client)
                    .WithMany(w => w.WorkRequests)
                    .HasForeignKey(w => w.ClientId)
                    .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(n => n.Notes)
                    .WithOne(w => w.WorkRequest)
                    .HasForeignKey(n => n.WorkRequestId)
                    .OnDelete(DeleteBehavior.Cascade);
                    
        }
    }
}
