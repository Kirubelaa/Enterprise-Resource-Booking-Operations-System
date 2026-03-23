using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BoookingSystemLibrary.Enums.Enums;

namespace BoookingSystemLibrary.Models.NewFolder
{
    public class Resource : BaseEntity.BaseEntity
    {
        public required string ResourceNumber { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int ResourceCategoryId { get; set; }
        public required decimal BasePricePerDay { get; set; } 
        public decimal? Capacity { get; set; }
        public string? Status { get; set; }
        public required bool RequiresApproval { get; set; }
        public ResourceStatus IsActive { get; set; }

        public ResourceCategory? Category { get; set; }
        public List<BookingResource.BookingResource> Bookings { get; set; } = new();
        public List<MaintenanceRecord.MaintenanceRecord> MaintenanceRecords { get; set; } = new();
        public List<AvailabilityBlock> AvailabilityBlocks { get; set; } = new();



    }
}
