using System;

namespace AirportBaggageManagement
{
internal abstract class Bagaj : ITakipEdilebilir, IKontrolEdilebilir, ITeslimEdilebilir
{
    private static int _sonrakiTakipNumarasi = 1000;
    public string BagajTakipNumarasi { get; }
    public string YolcuAd { get; set; }
    public string YolcuSoyad { get; set; }
    public string UcusNumarasi { get; set; }

    private int _bagajAgirligi;

    public int BagajAgirligi
    {
        get { return _bagajAgirligi; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Bagaj ağırlığı 0'dan büyük olmalıdır.");
            }

            _bagajAgirligi = value;
        }
    }

    public string VarisNoktasi { get; set; }
    public BagajDurumu BagajDurum { get; private set; }
    public string BagajKonum { get; set; }

    public Bagaj(string yolcuAd, string yolcuSoyad, string ucusNumarasi, int bagajAgirligi,
        string varisNoktasi, BagajDurumu bagajDurum, string bagajKonum)
    {
        BagajTakipNumarasi = $"BGJ-{++_sonrakiTakipNumarasi}";
        YolcuAd = yolcuAd;
        YolcuSoyad = yolcuSoyad;
        UcusNumarasi = ucusNumarasi;
        BagajAgirligi = bagajAgirligi;
        VarisNoktasi = varisNoktasi;
        BagajDurum = bagajDurum;
        BagajKonum = bagajKonum;
    }

    public abstract decimal UcretHesapla();
    public abstract bool GuvenlikKontrolu();

    public void AgirlikKontrolu()
    {
        if (BagajAgirligi <= 0)
        {
            throw new InvalidOperationException("Bagaj ağırlığı 0'dan büyük olmalıdır.");
        }
    }

    public void KonumGuncelle(string yeniKonum)
    {
        BagajKonum = yeniKonum;
    }

    public void BilgileriGoster()
    {
        Console.WriteLine($"Yolcu Ad: {YolcuAd}");
        Console.WriteLine($"Yolcu Soyad: {YolcuSoyad}");
        Console.WriteLine($"Varış Noktası: {VarisNoktasi}");
        Console.WriteLine($"Bagaj Ağırlığı: {BagajAgirligi}");
        Console.WriteLine($"Bagaj Takip Numarası: {BagajTakipNumarasi}");
        Console.WriteLine($"Bagaj Konum: {BagajKonum}");
        Console.WriteLine($"Bagaj Durumu: {BagajDurum}");
        Console.WriteLine($"Bagaj Ücreti: {UcretHesapla()}");
    }

    public void TakipBilgisiGoster()
    {
        Console.WriteLine($"Takip numarası: {BagajTakipNumarasi}");
        Console.WriteLine($"Durum: {BagajDurum}");
        Console.WriteLine($"Son bilinen konum: {BagajKonum}");
    }

    public void TeslimEt()
    {
        if (BagajDurum == BagajDurumu.TeslimEdildi)
        {
            throw new InvalidOperationException("Bagaj daha önce teslim edilmiş.");
        }

        DurumGuncelle(BagajDurumu.TeslimEdildi.ToString());
        KonumGuncelle("Teslim noktası");
    }

    public void TeslimatDurumuGoster()
    {
        Console.WriteLine($"Teslimat durumu: {BagajDurum}");
        Console.WriteLine($"Konum: {BagajKonum}");
    }

    public void DurumGuncelle(string yeniDurum)
    {
        if (Enum.TryParse(yeniDurum, true, out BagajDurumu durum))
        {
            BagajDurum = durum;
        }
        else
        {
            throw new ArgumentException("Geçersiz bagaj durumu.", nameof(yeniDurum));
        }
    }
}
}
