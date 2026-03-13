using BoookingSystemLibrary.Models.Bookings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoookingSystemLibrary.Models.Customer
{
    public class Customer : BaseEntity.BaseEntity
    {
        public int CustomerNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public bool IsActive { get; set; }

        public List<Booking> Bookings { get; set; }
        public List<Invoice> Invoices { get; set; }





    }
}
