using System;

namespace AirportBaggageManagement
{
    internal class OzelBagaj : Bagaj
    {
        public string OzelBagajTuru { get; }

        public OzelBagaj(
            string yolcuAd,
            string yolcuSoyad,
            string ucusNumarasi,
            int bagajAgirligi,
            string varisNoktasi,
            BagajDurumu bagajDurum,
            string bagajKonum,
            string ozelBagajTuru)
            : base(yolcuAd, yolcuSoyad, ucusNumarasi, bagajAgirligi,
                   varisNoktasi, bagajDurum, bagajKonum)
        {
            OzelBagajTuru = ozelBagajTuru;
        }

        public override decimal UcretHesapla()
        {
            return 750m + (BagajAgirligi * 50m);
        }

        public override bool GuvenlikKontrolu()
        {
            return string.Equals(OzelBagajTuru,"Spor ekipmanı",StringComparison.OrdinalIgnoreCase)
            || string.Equals(OzelBagajTuru,"Müzik aleti",StringComparison.OrdinalIgnoreCase);
        }
    }
}
