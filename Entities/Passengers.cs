using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json.Serialization;

namespace TicketBookingSystem.Models
{
    public class Passengers
    {
        public int Id { get; set; }
        public required string PassengerName { get; set; }
        public required string PassengerPhone { get; set; }
        public required string passportNumber { get; set; }
        public required string Gender { get; set; }

        public int BookingId { get; set; }
        public required int UserId { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public DateTime CreatedAt { get; set; }

        [JsonIgnore]
        public User? User {get; set;}
        [JsonIgnore]
        public Booking? Booking { get; set;}

        public required List<Services> Services { get; set; }


    }

    public class PassengerConfiguration:IEntityTypeConfiguration<Passengers>
    {
        public void Configure(EntityTypeBuilder<Passengers> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.PassengerName).IsRequired().HasMaxLength(100);
            builder.Property(x => x.PassengerPhone).IsRequired().HasMaxLength(20);
            builder.Property(x => x.passportNumber).IsRequired().HasMaxLength(50);
            builder.Property(x => x.Gender).IsRequired().HasMaxLength(20);

            builder.Property(x => x.BookingId).IsRequired();
            builder.Property(x => x.UserId).IsRequired();
            builder.Property(x => x.UpdatedBy).IsRequired();
            builder.Property(x => x.UpdatedOn).IsRequired().HasDefaultValueSql("NOW()");
            builder.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("NOW()");

            builder.HasOne(x => x.Booking)
                   .WithMany(b => b.Passengers)
                   .HasForeignKey(x => x.BookingId);

            builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UpdatedBy).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
