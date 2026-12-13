using System;
using System.Collections.Generic;

namespace AirportBaggageManagement
{
    internal class Yolcu
    {
        private int _yolcuNumarasi;

        public int YolcuNumarasi
        {
            get { return _yolcuNumarasi; }
            private set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Yolcu numarası 0'dan büyük olmalıdır.");
                }

                _yolcuNumarasi = value;
            }
        }

        public string YolcuAd { get; set; }
        public string YolcuSoyad { get; set; }
        public string PasaportNum { get; private set; }
        public string UcusNum { get; private set; }
        public List<Bagaj> YolcuBagajlari { get; } = new();

        public Yolcu(int yolcuNumarasi, string yolcuAd, string yolcuSoyad,
            string pasaportNum, string ucusNum)
        {
            YolcuNumarasi = yolcuNumarasi;
            YolcuAd = yolcuAd;
            YolcuSoyad = yolcuSoyad;
            PasaportNum = pasaportNum;
            UcusNum = ucusNum;
        }

        public void BilgiGoster()
        {
            System.Console.WriteLine($"Yolcu numarası: {YolcuNumarasi}");
            System.Console.WriteLine($"Yolcu ad soyad: {YolcuAd} {YolcuSoyad}");
            System.Console.WriteLine($"Pasaport numarası: {PasaportNum}");
            System.Console.WriteLine($"Uçuş numarası: {UcusNum}");
        }
    }
}

