namespace AirportBaggageManagement
{
    internal class StandartBagaj : Bagaj
    {
        public StandartBagaj(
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
            int fazlaAgirlik = BagajAgirligi - 23;
            if (fazlaAgirlik < 0)
            {
                fazlaAgirlik = 0;
            }

            return fazlaAgirlik * 150m;
        }

        public override bool GuvenlikKontrolu()
        {
            return BagajAgirligi <= 23;
        }
    }
}
