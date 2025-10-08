using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TicketBookingSystem.Models;
using Microsoft.EntityFrameworkCore.Proxies;

namespace TicketBookingSystem.DataAccess.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<Passengers> Passengers => Set<Passengers>();
        public DbSet<Services> Services => Set<Services>();
        public DbSet<Invoices> invoices => Set<Invoices>();
        public DbSet<InvoiceDetails> invoicesDetails => Set<InvoiceDetails>();
        


        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder
        //        .UseLazyLoadingProxies()
        //        .UseNpgsql("Host=localhost;Database=bookingdb;Username=postgres;Password=Shahed.2020;");
        //}
    }
}
