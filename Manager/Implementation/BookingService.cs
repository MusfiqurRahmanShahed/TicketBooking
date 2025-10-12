using Mapster;
using TicketBookingSystem.ApiResponse;
using TicketBookingSystem.Domain.DataAccess.Interfaces;
using TicketBookingSystem.DTOs.BookingDto;
using TicketBookingSystem.Manager.Interface;
using TicketBookingSystem.Models;

namespace TicketBookingSystem.Domain.Manager.Implementation
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IInvoiceService _invoiceService;
        private readonly IPassengerService _passengerService;
        private readonly IServiceService _serviceService;

        public BookingService(
            IBookingRepository bookingRepository,
            IInvoiceService invoiceService, 
            IPassengerService passengerService, 
            IServiceService serviceService)
        {
            _bookingRepository = bookingRepository;
            _invoiceService = invoiceService;
            _passengerService = passengerService;
            _serviceService = serviceService;
        }

        public async Task<IEnumerable<GetBookingDto>> GetAllBookingDtos()
        {
            var bookingList = await _bookingRepository.GetAllAsync();
            return bookingList.Adapt<IEnumerable<GetBookingDto>>();
        }

        public async Task<ApiResponse<GetBookingDto?>> GetBookingByIdAsync(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                return new ApiResponse<GetBookingDto?>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Success = false,
                    Message = "Your Desire Booking not found!!",
                    Data = null,
                    Errors = new List<string> { $"No booking with ID: {id} " },
                    Timestamp = DateTime.UtcNow
                };
            }

            var dto = booking?.Adapt<GetBookingDto>();
            return new ApiResponse<GetBookingDto?>
            {
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "Booking retrived successfully!!",
                Data = dto,
                Timestamp = DateTime.UtcNow
            };
        }
        
        public async Task<ApiResponse<GetBookingDto>> CreateBookingAsync(CreateBookingDto createBookingDto)
        {
            var booking = createBookingDto.Adapt<Booking>();
            booking.status = createBookingDto.Status;
            booking.CreatedAt = DateTime.UtcNow;
            booking.UpdatedDate = DateTime.UtcNow;

            await _bookingRepository.AddAsync(booking);
            //return booking.Adapt<GetBookingDto>();
            return new ApiResponse<GetBookingDto>
            {
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "Booking created successfully!!",
                Data = booking.Adapt<GetBookingDto>(),
                Timestamp = DateTime.UtcNow
            };
        }

        public async Task<ApiResponse<GetBookingDto>> UpdateBookingAsync(int id, UpdateBookingDto updateBookingDto)
        {
            var existingBooking = await _bookingRepository.GetByIdAsync(id);
            if (existingBooking == null)
                return new ApiResponse<GetBookingDto>
                {
                    StatusCode = StatusCodes.Status200OK,
                    Success = true,
                    Message = "Booking created successfully!!",
                    Data = null,
                    Timestamp = DateTime.UtcNow
                };

            existingBooking.Source = updateBookingDto.Source;
            existingBooking.Destination = updateBookingDto.Destination;
            existingBooking.status = updateBookingDto.Status;
            existingBooking.TotalFee = updateBookingDto.TotalFee;
            existingBooking.UpdatedDate = DateTime.UtcNow;

            await _bookingRepository.UpdateAsync(existingBooking);
            return new ApiResponse<GetBookingDto>
            {
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "Booking created successfully!!",
                Data = existingBooking.Adapt<GetBookingDto>(),
                Timestamp = DateTime.UtcNow
            };
        }

        public async Task<bool> DeleteBookingAsync(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
                return false;

            await _bookingRepository.DeleteAsync(id);
            return true;
        }
    }
}