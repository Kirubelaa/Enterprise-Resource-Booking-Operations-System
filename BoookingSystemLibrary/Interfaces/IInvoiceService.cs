using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoookingSystemLibrary.Service
{
    public interface IInvoiceService
    {
        public Task GenerateInvoice(int bookingId);

        public Task DeleteInvoice(int bookingId);

        public Task GetInvoiceByBookingId(int bookingId);

        public Task GetInvoiceStatus(int bookingId, Enum @enum);

    }
}
