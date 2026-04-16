using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoookingSystemLibrary.Service
{
    public interface IResourceService
    {
        public Task CreateResource(string name, string description, decimal pricePerHour);
        public Task UpdateResource(int resourceId, string name, string description, decimal pricePerHour);
        public Task DeleteResource(int resourceId);
        public Task GetResourceById(int resourceId);
        public Task GetAllResources();
        public Task GetResourceStatuse(Enum @enum, int resourceId);
    }
}
