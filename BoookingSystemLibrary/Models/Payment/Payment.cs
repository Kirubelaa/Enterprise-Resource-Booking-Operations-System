using BoookingSystemLibrary.Models.Bookings;
using BoookingSystemLibrary.Models.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BoookingSystemLibrary.Enums.Enums;

namespace BoookingSystemLibrary.Models
{
    public class Payment : BaseEntity.BaseEntity
    {
        public int BookingId { get; set; }
        public int RegisteredByUserId { get; set; }

        public required decimal Amount { get; set; }
        public required DateTime PaymentDate { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public string? ReferenceNumber { get; set; }
        public Booking? Booking { get; set; }
        public User.User? RegiseterdByUser { get; set; }

    }
}
