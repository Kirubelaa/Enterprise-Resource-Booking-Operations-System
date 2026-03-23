using BoookingSystemLibrary.Models.Bookings;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoookingSystemLibrary.Models.User
{
    public class User : BaseEntity.BaseEntity
    {
        public required string Username { get; set; }
        public required string PasswordHash { get; set; }
        public required string Email { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public bool IsActive { get; set; }
        [Key]
        public int RoleId { get; set; }
        public Role Role { get; set; }
        // one role belongs to one user

        public List<Booking> Bookings { get; set; }
        //one role has many bookings
        public List<AuditLog.AuditLog> AuditLogs { get; set; }
    }
}
