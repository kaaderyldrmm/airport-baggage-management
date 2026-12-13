namespace AirportBaggageManagement
{
    internal class KabinBagaji : Bagaj
    {
        public KabinBagaji(
            string yolcuAd,
            string yolcuSoyad,
            string ucusNumarasi,
            int bagajAgirligi,
            string varisNoktasi,
            BagajDurumu bagajDurum,
            string bagajKonum)
            : base(yolcuAd, yolcuSoyad, ucusNumarasi, bagajAgirligi,
                   varisNoktasi, bagajDurum, bagajKonum)
        {
        }

        public override decimal UcretHesapla()
        {
            int fazlaAgirlik = BagajAgirligi - 8;
            if (fazlaAgirlik < 0)
            {
                fazlaAgirlik = 0;
            }

            return fazlaAgirlik * 200m;
        }

        public override bool GuvenlikKontrolu()
        {
            return BagajAgirligi <= 8;
        }
    }
}
