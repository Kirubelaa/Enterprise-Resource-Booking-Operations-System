using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoookingSystemLibrary.Service
{
    public interface ICustomerService  
    {
        public Task CreateCustomer(string firstname, string lastname, string emali, string city);
        public Task UpdateCustomer(string firstname, string lastname, string email, string city);
        public Task DeleteCustomer(string CustomerId);
        public Task GetCustomerById(string customerId);
        public Task GetAllCustomers();

    }
}
