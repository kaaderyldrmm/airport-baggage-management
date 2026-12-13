using System;
using System.Collections.Generic;

namespace AirportBaggageManagement
{
    internal class Ucus
    {
        public string UcusNumarasi { get; set; }
        public string KalkisNoktasi { get; set; }
        public string VarisNoktasi { get; set; }
        private int _maxBagajKapasitesi;

        public int MaxBagajKapasitesi
        {
            get {return _maxBagajKapasitesi;}
            set
            {
                if (value <=0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Bagaj kapasitesi 0'dan büyük olmalıdır.");
                }
                _maxBagajKapasitesi = value;
            }
        }
        public int MevcutBagajAgirligi { get; private set; }
        public bool UcusDurumu { get; set; }
        public int UcagaYuklenenBagaj { get; private set; }

        private readonly List<Bagaj> _bagajlar = new();
        public IReadOnlyList<Bagaj> YuklenenBagajlar => _bagajlar.AsReadOnly();

        public bool BagajYukle(Bagaj bagaj)
        {
            if (bagaj == null)
            {
                throw new ArgumentNullException(nameof(bagaj));
            }

            if (_bagajlar.Contains(bagaj))
            {
                return false;
            }

            int yeniToplam = MevcutBagajAgirligi + bagaj.BagajAgirligi;

            if (yeniToplam > MaxBagajKapasitesi)
            {
                return false;
            }

            _bagajlar.Add(bagaj);
            MevcutBagajAgirligi = yeniToplam;
            UcagaYuklenenBagaj++;

            return true;
        }
        public Ucus (string ucusNumarasi, string kalkisNoktasi, string varisNoktasi, int maxBagaj, bool ucusDurum)
        {
            UcusNumarasi=ucusNumarasi;
            KalkisNoktasi=kalkisNoktasi;
            VarisNoktasi=varisNoktasi;
            MaxBagajKapasitesi= maxBagaj;
            UcusDurumu=ucusDurum;
        }

        public bool BagajCikar(Bagaj bagaj)
        {
            if (bagaj== null)
            {
                throw new ArgumentOutOfRangeException(nameof(bagaj));
            }
            if (!_bagajlar.Remove(bagaj))
            {
                return false;
            }
            MevcutBagajAgirligi -= bagaj.BagajAgirligi;
            UcagaYuklenenBagaj--;
            return true;
        }

        public void UcakBilgileri()
        {
            System.Console.WriteLine($"Uçuş numarası: {UcusNumarasi}");
            System.Console.WriteLine($"Kalkış noktası: {KalkisNoktasi}");
            System.Console.WriteLine($"Varış noktası: {VarisNoktasi}");
            System.Console.WriteLine($"Maksimum bagaj kapasitesi: {MaxBagajKapasitesi}");
            System.Console.WriteLine($"Yüklenen bagaj sayısı: {YuklenenBagajlar.Count}");
            System.Console.WriteLine($"Uçuş aktif mi: {(UcusDurumu? "EVET" : "HAYIR")}");
        }
    }
}
