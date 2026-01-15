using System;
using MusicStoreOOP.Domain;

namespace MusicStoreOOP.Services
{
    public class OrderPaidEventArgs : EventArgs
    {
        public Order DonHang { get; }
        public OrderPaidEventArgs(Order donHang) { DonHang = donHang; }
    }
}