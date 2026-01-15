using System;

namespace MusicStoreOOP.Domain
{
    /// <summary>
    /// Sản phẩm nhạc cụ.
    /// </summary>
    public class Product
    {
        public string Ma { get; }
        public string Ten { get; }
        public InstrumentCategory Loai { get; }
        public string ThuongHieu { get; }
        public decimal DonGia { get; } // VND per unit (demo)
        public int TonKho { get; private set; }

        public Product(string ma, string ten, InstrumentCategory loai, string thuongHieu, decimal donGia, int tonKho)
        {
            if (string.IsNullOrWhiteSpace(ma)) throw new ArgumentException(nameof(ma));
            if (string.IsNullOrWhiteSpace(ten)) throw new ArgumentException(nameof(ten));
            if (donGia < 0) throw new ArgumentOutOfRangeException(nameof(donGia));
            if (tonKho < 0) throw new ArgumentOutOfRangeException(nameof(tonKho));

            Ma = ma;
            Ten = ten;
            Loai = loai;
            ThuongHieu = thuongHieu;
            DonGia = donGia;
            TonKho = tonKho;
        }

        public void GiamTonKho(int soLuong)
        {
            if (soLuong <= 0) throw new ArgumentOutOfRangeException(nameof(soLuong));
            if (TonKho < soLuong) throw new InvalidOperationException("Not enough stock.");
            TonKho -= soLuong;
        }

        public override string ToString()
        {
            return $"{Ma} | {Ten} | {Loai} | {ThuongHieu} | {DonGia:n0} đ/cái | stock={TonKho} cái";
        }
    }
}