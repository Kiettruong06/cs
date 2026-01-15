using System;
using RiceStoreOOP.Domain;

namespace RiceStoreOOP.Services
{
    public class OrderCreatedEventArgs : EventArgs
    {
        public Order Order { get; }
        public OrderCreatedEventArgs(Order order) { Order = order; }
    }
}