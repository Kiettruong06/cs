using System;
using RiceStoreOOP.Domain;

namespace RiceStoreOOP.Services
{
    public class OrderPaidEventArgs : EventArgs
    {
        public Order Order { get; }
        public OrderPaidEventArgs(Order order) { Order = order; }
    }
}