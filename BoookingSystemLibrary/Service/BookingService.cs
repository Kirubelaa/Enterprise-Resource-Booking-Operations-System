using BoookingSystemLibrary.Models.BookingResource;
using BoookingSystemLibrary.Models.Bookings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BoookingSystemLibrary.Enums.Enums;

namespace BoookingSystemLibrary.Service
{
    public class BookingService : IBookingService
    {
        public async Task ApprovedBooking(int ApprovedByUserId, int bookingId)
        {
            throw new NotImplementedException();
        }

        public Task CalculatedPrice(decimal totalPrice, List<BookingResource> resource, DateTime startDate, DateTime endDate)
        {
            throw new NotImplementedException();
        }

        public Task CancelBooking(int bookingId, string? notes)
        {
            throw new NotImplementedException();
        }

        public Task CreateBooking(string bookingNumber, int CreatedByUser, int customerId, DateTime StartDate, DateTime EndDate, List<BookingResource> resource, BookingStatus bookingStatus)
        {
                throw new ArgumentException();

        }

        public Task DeleteBooking(int CustomerId)
        {
            throw new NotImplementedException();
        }

        public Task GetAllBookings(int CustomerId)
        {
            throw new NotImplementedException();
        }

        public Task GetBookingByIdOrNumber(int bookingId, string BookingNumber)
        {
            throw new NotImplementedException();
        }

        public Task UpdateBooking(int bookingId, DateTime startDate, DateTime endDate, string? notes)
        {
            throw new NotImplementedException();
        }
    }
}
