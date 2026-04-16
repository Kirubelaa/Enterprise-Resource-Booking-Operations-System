using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoookingSystemLibrary.Service
{
    public interface IAvaliblityService
    {
        public Task IsResourceAvailable(int resourceId, DateTime startDate, DateTime endDate);
        public Task HasBookingConflict(int resourceId, DateTime startDate, DateTime enddate);
        public Task HasAvailabilityBlockConflict(int resourceId, DateTime startDate, DateTime endDate);
        public Task GetAvailableResources(DateTime startDate, DateTime endDate);
        public Task IsDateRangeValid(DateTime startDate, DateTime endDate);
        public Task HasManintenanceConflict(int resourceId, DateTime startDate, DateTime endDate);

    }
}
