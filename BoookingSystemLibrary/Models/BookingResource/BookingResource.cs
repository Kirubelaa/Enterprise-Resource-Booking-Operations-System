using BoookingSystemLibrary.Models.Bookings;
using BoookingSystemLibrary.Models.NewFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoookingSystemLibrary.Models.BookingResource
{
    public class BookingResource  
    {
        public int BookingId { get; set; }
        public int ResourceId { get; set; }
        public decimal PriceAtBookingTime { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal? DiscountPercent { get; set; }
        public string? Description { get; set; }
        public int Quantity { get; set; }
        public Booking Booking { get; set; } 
        public Resource Resource { get; set; } 
    }
}
