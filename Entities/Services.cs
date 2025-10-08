using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json.Serialization;

namespace TicketBookingSystem.Models
{
    public class Services
    {
        public int Id { get; set; }
        
        public required string ServiceName { get; set; }
        public decimal Price { get; set; }
        public required string ServiceDescription { get; set; }

        public int PassengerId { get; set; } // FK
        public int UserId { get; set; } // FK
        public required int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public DateTime CreatedAt { get; set; }


        [JsonIgnore]
        public User? User { get; set; }
        [JsonIgnore]
        public Passengers? Passengers { get; set; }

    }

    public class ServiceConfiguration:IEntityTypeConfiguration<Services>{
        public void Configure(EntityTypeBuilder<Services> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x  => x.ServiceName).IsRequired().HasMaxLength(50);
            builder.Property(x => x.Price).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(x => x.ServiceDescription).IsRequired().HasMaxLength(100);

            builder.Property(x => x.PassengerId).IsRequired();
            builder.Property(x => x.UserId).IsRequired();
            builder.Property(x => x.UpdatedBy).IsRequired();
            builder.Property(x => x.UpdatedOn).HasDefaultValueSql("NOW()");
            builder.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("NOW()");

            builder.HasOne(x => x.Passengers).WithMany(s => s.Services).HasForeignKey(x=>x.PassengerId);
            builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
            builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UpdatedBy);

        }
    }

}
