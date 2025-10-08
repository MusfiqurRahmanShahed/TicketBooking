using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Npgsql.EntityFrameworkCore.PostgreSQL.Query.Expressions.Internal;
using System.Text.Json.Serialization;

namespace TicketBookingSystem.Models
{
    public class InvoiceDetails
    {
        public int Id { get; set; }

        public required string ItemDescription { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public int InvoiceId { get; set; } //FK
        public int UserId { get; set; } //FK
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public DateTime CreatedAT { get; set; }

        [JsonIgnore]
        public Invoices? Invoices { get; set; }
        public User? User { get; set; }



    }
    public class InvoiceDetailsConfiguration:IEntityTypeConfiguration<InvoiceDetails>
    {
        public void Configure(EntityTypeBuilder<InvoiceDetails> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ItemDescription).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Quantity).IsRequired().HasColumnType("integer");
            builder.Property(x => x.UnitPrice).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(x => x.TotalAmount).IsRequired().HasColumnType("decimal(18,2)");

            builder.Property(x => x.InvoiceId).IsRequired();
            builder.Property(x => x.UserId).IsRequired();
            builder.Property(x=>x.UpdatedBy).IsRequired();
            builder.Property(x => x.UpdatedOn).HasDefaultValueSql("NOW()");
            builder.Property(x => x.CreatedAT).IsRequired().HasDefaultValueSql("NOW()");


            builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.User).WithMany().HasForeignKey(x=> x.UpdatedBy).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Invoices).WithMany(b => b.InvoiceDetails).HasForeignKey(x => x.InvoiceId);

        }
    }
}
