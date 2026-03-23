using BoookingSystemLibrary.Models.NewFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BoookingSystemLibrary.Enums.Enums;

namespace BoookingSystemLibrary.Models.MaintenanceRecord
{
    public class MaintenanceRecord : BaseEntity.BaseEntity
    {
        public int ResourceId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Description { get; set; }
        public decimal Cost { get; set; }
        public MaintenanceStatus Status { get; set; }

        public int CreatedByUserId { get; set; }

        public Resource? Resource { get; set; }
        public User.User? CreatedByUser { get; set; }

    }
}
