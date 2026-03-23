using BoookingSystemLibrary.Models.Bookings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BoookingSystemLibrary.Enums.Enums;

namespace BoookingSystemLibrary.Models
{
    public class Invoice : BaseEntity.BaseEntity
    {
        public required string InvoiceNumber { get; set; }
        public int BookingId { get; set; }
        public int CustomerId { get; set; }
        public decimal Amount { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public InvoiceStatus InvoiceStatus { get; set; }
        public Booking? Booking { get; set; }
        public Customer.Customer? Customer { get; set; }
    }
}
