using BoookingSystemLibrary.Models.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoookingSystemLibrary.Models.Bookings
{
    public class Booking : BaseEntity.BaseEntity
    {
        public string BookingNumber { get; set; }
        public int CustomerId { get; set; }
        public int CreatedByUserId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool BookingStatus { get; set; }
        public string Notes { get; set; }
        public int ApprovedByUserId { get; set; }
        public DateTime ApprovedDate { get; set; }
        public decimal TotalPrice { get; set; }

        public Customer.Customer Customer { get; set; }

        public Invoice Invoice { get; set; }
        public User.User CreatedByUser { get; set; }
        public User.User ApprovedByUser { get; set; }
        public List<BookingResource.BookingResource> BookingResources { get; set; }

        public List<Payment> Payments { get; set; }


    }
}
