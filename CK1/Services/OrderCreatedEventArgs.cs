using System;
using MusicStoreOOP.Domain;

namespace MusicStoreOOP.Services
{
    public class OrderCreatedEventArgs : EventArgs
    {
        public Order DonHang { get; }
        public OrderCreatedEventArgs(Order donHang) { DonHang = donHang; }
    }
}