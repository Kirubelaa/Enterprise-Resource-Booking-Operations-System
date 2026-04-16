using BoookingSystemLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoookingSystemLibrary.Service
{
    public interface IPaymentService
    {
        public Task ProcessPayment(int bookingId, decimal amount, string paymentMethod);
        public Task RefundPayment(int bookingId, decimal amount, string paymentMethod);
        public Task GetPaymentDetails(int bookingId);
        public Task GetAllPaymentsForBooking(int bookingId);
        public Task ValidatePaymentMethod(string paymentMethod);
        public Task<Invoice> GenerateInvoice(int bookingId);
        public Task SendPaymentConfirmation(int bookingId, string email);
        public Task HandlePaymentFailure(int bookingId, string reason);
        public Task ApplyDiscounts(int bookingId, decimal discountAmount);
        public Task CalculateTotalAmount(int bookingId);
    }
}
