using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoookingSystemLibrary.Models.NewFolder
{
    public class Resource : BaseEntity.BaseEntity
    {
        public string ResourceNumber { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int ResourceCategoryId { get; set; }
        public decimal BasePricePerDay { get; set; } 
        public decimal Capacity { get; set; }
        public bool Status { get; set; }
        public bool RequiresApproval { get; set; }
        public bool IsActive { get; set; }

        public ResourceCategory Category { get; set; }
        public List<BookingResource.BookingResource> Bookings { get; set; }
        public List<MaintenanceRecord.MaintenanceRecord> MaintenanceRecords { get; set; }
        public List<AvailabilityBlock> AvailabilityBlocks { get; set; }



    }
}
