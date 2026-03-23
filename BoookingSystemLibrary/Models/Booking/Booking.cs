using BoookingSystemLibrary.Models.User;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BoookingSystemLibrary.Enums.Enums;

namespace BoookingSystemLibrary.Models.Bookings
{
    public class Booking : BaseEntity.BaseEntity
    {
        //KEY       
        public required string BookingNumber { get; set; }
        //Fk
        public int CustomerId { get; set; }
        //Fk
        public int CreatedByUserId { get; set; }
        //Required
        public DateTime StartDate { get; set; }
        //Required

        public DateTime EndDate { get; set; }
        //enum
        public BookingStatus BookingStatus { get; set; }
        //nullable
        public string? Notes { get; set; }

        public  int? ApprovedByUserId { get; set; }
        //required
        public DateTime? ApprovedDate { get; set; }
        //required just for calculation, not stored in db
        public decimal TotalPrice { get; set; }

        // one booking belongs to one customer
        public Customer.Customer? Customer { get; set; }
        // one booking has one invoice
        public Invoice? Invoice { get; set; }
        public User.User? CreatedByUser { get; set; }
        public User.User? ApprovedByUser { get; set; }
        // one booking has many booking resources
        public List<BookingResource.BookingResource> BookingResources { get; set; } = new ();
        public List<Payment> Payments { get; set; } = new();


    }
}
