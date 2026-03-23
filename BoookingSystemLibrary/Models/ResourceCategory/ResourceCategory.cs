using BoookingSystemLibrary.Models.NewFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoookingSystemLibrary.Models
{
    public class ResourceCategory : BaseEntity.BaseEntity
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public List<Resource> Resources { get; set; }
    }
}
