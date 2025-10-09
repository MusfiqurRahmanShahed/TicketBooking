using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace TicketBookingSystem.Models
{
    public class Booking
    {
        public int Id { get; set; }


        public string Source { get; set; } = "";
        public string Destination { get; set; } = "";
        public required string status { get; set; } = "Pending";
        public decimal TotalFee {  get; set; }  
        public int UserId { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime ? CreatedAt { get; set; }
        public DateTime UpdatedDate { get; set; }


        public User? User { get; set; }
        public required List<Passengers> Passengers { get; set; }     
        public Invoices? Invoices { get; set; }


        public class BookingConfiguration : IEntityTypeConfiguration<Booking>
        {
            public void Configure(EntityTypeBuilder<Booking> builder)
            {
                builder.HasKey(x => x.Id);
                builder.Property(b=>b.Id).ValueGeneratedOnAdd();

                builder.Property(x => x.status).IsRequired().HasMaxLength(20);
                builder.Property(b => b.Source).IsRequired();
                builder.Property(b => b.Destination).IsRequired();
                builder.Property(x => x.TotalFee).IsRequired().HasColumnType("decimal(18,2)");
            
                builder.Property(u => u.UserId).IsRequired();
                builder.Property(x => x.UpdatedBy).IsRequired();
                builder.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
                builder.Property(x => x.UpdatedDate).HasDefaultValueSql("NOW()");


                
                builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);

            }
        }
    }

}

