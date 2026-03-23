using BoookingSystemLibrary.Models.NewFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoookingSystemLibrary.Models
{
    public class AvailabilityBlock : BaseEntity.BaseEntity
    {
        public int ResourceId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; }
        public string BlockType { get; set; } // e.g., "Maintenance", "Holiday", "Other"
        public Resource? Resource { get; set; }
        public User.User? CreatedByUser { get; set; }
}
}
