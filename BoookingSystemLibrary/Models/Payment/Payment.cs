using BoookingSystemLibrary.Models.Bookings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoookingSystemLibrary.Models
{
    public class Payment
    {
        public int BookingId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
        public string paymentStatus { get; set; }
        public int ReferenceNumber { get; set; }
        public Booking Booking { get; set; }

        public User.User RegiseterdByUser { get; set; }

    }
}
