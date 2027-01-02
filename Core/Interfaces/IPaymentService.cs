using System;
using Core.Entities;

namespace Core.Interfaces;

public interface IPaymentService
{
    Task<ShoppingCart?> CreateOrUpdatepaymentIntent(string cartId);
    Task<string> RefundPayment(string paymentIntentId);
}
