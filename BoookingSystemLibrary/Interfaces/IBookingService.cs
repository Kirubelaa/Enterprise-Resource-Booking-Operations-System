using BoookingSystemLibrary.Models.BookingResource;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BoookingSystemLibrary.Enums.Enums;

namespace BoookingSystemLibrary.Service
{
    public interface IBookingService
    {
        public Task CreateBooking(string bookingNumber, int CreatedByUser, int customerId, DateTime StartDate, DateTime EndDate, List<BookingResource> resource, BookingStatus bookingStatus );
        public Task UpdateBooking( int bookingId, DateTime startDate, DateTime endDate, string? notes);
        public Task DeleteBooking(int CustomerId);
        public Task GetBookingByIdOrNumber(int bookingId, string BookingNumber);
        public Task ApprovedBooking(int ApprovedByUserId,int bookingId);
        public Task GetAllBookings(int CustomerId);
        public Task CancelBooking(int bookingId, string? notes);

        public Task CalculatedPrice(decimal totalPrice, List<BookingResource> resource, DateTime startDate, DateTime endDate);
    }
}
