using AutoMapper;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using TicketBookingSystem;
using TicketBookingSystem.DataAccess.Data;
using TicketBookingSystem.DataAccess.Implementations;
using TicketBookingSystem.DataAccess.Interfaces;
using TicketBookingSystem.Domain.DataAccess.Interfaces;
using TicketBookingSystem.Domain.DTOs.UserDto;
using TicketBookingSystem.Domain.Manager.Implementation;
using TicketBookingSystem.DTOs.BookingDto;
using TicketBookingSystem.DTOs.InvoiceDetialsDto;
using TicketBookingSystem.DTOs.InvoiceDto;
using TicketBookingSystem.DTOs.PassengerDto;
using TicketBookingSystem.DTOs.ServiceDto;
using TicketBookingSystem.DTOs.UserDto;
using TicketBookingSystem.Manager.Implementation;
using TicketBookingSystem.Manager.Interface;
using TicketBookingSystem.Models;
using IMapper = MapsterMapper.IMapper;

var builder = WebApplication.CreateBuilder(args);

// PostgreSQL connection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ==================== DEPENDENCY INJECTION ====================

// USER
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

// BOOKING
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IBookingService, BookingService>();

// PASSENGER
builder.Services.AddScoped<IPassengerRepository, PassengerRepository>();
builder.Services.AddScoped<IPassengerService, PassengerService>();

// SERVICE
builder.Services.AddScoped<IServiceRepository, ServiceRepository>();
builder.Services.AddScoped<IServiceService, ServiceService>();

// INVOICE
builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();

// INVOICE DETAILS
builder.Services.AddScoped<IInvoiceDetailsRepository, InvoiceDetailsRepository>();
builder.Services.AddScoped<IInvoiceDetailsService, InvoiceDetailsService>();

// ==================== END DEPENDENCY INJECTION ====================


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
