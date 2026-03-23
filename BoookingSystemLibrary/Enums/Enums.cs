using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoookingSystemLibrary.Enums
{
    public class Enums
    {
        public enum BookingStatus
        {
            Pending = 0,
            Approved = 1,
            Rejected = 2,
            Cancelled = 3,
            Completed = 4,
            Active = 5
        }
        public enum  CustomerType
        {
            Private = 0,
            Business = 1,
        }
        public enum ResourceStatus
        {
            Available = 0,
            Booked = 1,
            UnderMaintenance = 2,
            OutOfService = 3,
            Blocked = 4
        }
        public enum UserRole
        {
            Admin = 0,
            Manager = 1,
            Staff = 2,
            Customer = 3
        }
       public enum PaymentMethod
        {
            CreditCard = 0,
            DebitCard = 1,
            PayPal = 2,
            BankTransfer = 3,
            Cash = 4
        }
        public enum PaymentStatus
        {
            Pending = 0,
            Completed = 1,
            Failed = 2,
            Refunded = 3
        }
    
        public enum InvoiceStatus
        {
            Unpaid = 0,
            Paid = 1,
            Overdue = 2,
            Cancelled = 3,
            Draft = 4
        }
        public enum MaintenanceStatus
        {
            Planned = 0,
            InProgress = 1,
            Completed = 2,
            Cancelled = 3
        }
        public enum AuditingAction
        {
            Create = 0,
            Update = 1,
            Delete = 2,
            Approve = 3,
            Login = 4,
            Logout = 5
        }


    }
}
