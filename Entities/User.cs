using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.ComponentModel.DataAnnotations;

namespace TicketBookingSystem.Models
{
    public class User
    {
        public int Id { get; set; }
        public required string UserName {  get; set; }

        [EmailAddress]
        public required string UserEmail { get; set; }
        public required string Password { get; set; }
        public string? phoneNumber { get; set; }

        public DateTime createdAt { get; set; }
    }

    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x=>x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.UserName).IsRequired().HasMaxLength(100);
            builder.Property(x => x.UserEmail).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Password).IsRequired().HasMaxLength(50);
            builder.Property(x => x.phoneNumber).HasMaxLength(20);

            builder.Property(x => x.createdAt).HasDefaultValueSql("NOW()");
        }
    }
}
