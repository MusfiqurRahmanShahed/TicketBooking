using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketBookingSystem;
using TicketBookingSystem.DTOs.BookingDto;
using TicketBookingSystem.Models;

namespace TicketBookingSystem.Manager.Interface
{
    public interface IBookingService
    {
        Task<IEnumerable<GetBookingDto>> GetAllBookingDtos();
    }
}
