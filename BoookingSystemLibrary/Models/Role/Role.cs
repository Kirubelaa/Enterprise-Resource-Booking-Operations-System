using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoookingSystemLibrary.Models
{
    public class Role : BaseEntity.BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<User.User> Users { get; set; }
        // one role has many users
    }
}
