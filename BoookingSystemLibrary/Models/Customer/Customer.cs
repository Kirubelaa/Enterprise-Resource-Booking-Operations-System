using BoookingSystemLibrary.Models.Bookings;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BoookingSystemLibrary.Enums.Enums;

namespace BoookingSystemLibrary.Models.Customer
{
    public class Customer : BaseEntity.BaseEntity
    {
        //KEY
        public required string CustomerNumber { get; set; }
        //Required Information about the customer //
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string City { get; set; }

        //Nullable information about the customer (optional) //
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public bool IsActive { get; set; }
        public CustomerType CustomerType { get; set; }

        //1 : M relationship with bookings and invoices
        public List<Booking> Bookings { get; set; } = new();
        public List<Invoice> Invoices { get; set; } = new();





    }
}
