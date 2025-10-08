using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json.Serialization;

namespace TicketBookingSystem.Models
{
    public class Invoices
    {
        public int Id { get; set; } // PK
        public decimal TotalAmount { get; set; }
        public int BookingId { get; set; } // FK
        public int UserId { get; set; } // Fk
        public DateTime UpdatedDate { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation
        public User? User { get; set; }
        public Booking? Booking { get; set; }
        public required List<InvoiceDetails> InvoiceDetails { get; set; }
    }

    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoices>
    {
        public void Configure(EntityTypeBuilder<Invoices> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.TotalAmount).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(x => x.BookingId).IsRequired();
            builder.Property(x => x.UserId).IsRequired();
            builder.Property(x => x.UpdatedDate).HasDefaultValueSql("NOW()");
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");

            builder.HasOne(x => x.Booking)
                   .WithOne(b => b.Invoices)
                   .HasForeignKey<Invoices>(x => x.BookingId);

            builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
