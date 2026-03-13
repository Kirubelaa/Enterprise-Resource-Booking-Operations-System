using BoookingSystemLibrary.Models.Bookings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoookingSystemLibrary.Models.User
{
    public class User : BaseEntity.BaseEntity
    {
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool IsActive { get; set; }
        public int RoleId { get; set; }
        public Role Role { get; set; }
        // one role belongs to one user

        public List<Booking> Bookings { get; set; }
        //one role has many bookings
        public List<AuditLog.AuditLog> AuditLogs { get; set; }
    }
}
