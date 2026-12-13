using System;
using System.Collections.Generic;
using AirportBaggageManagement;

bool devamEt = true;
List<Yolcu> yolcular = new();

Yolcu yolcu1 = new Yolcu(101, "Zeynep", "ATALAY", "U12345678", "TK302");
Yolcu yolcu2 = new Yolcu(102, "Cihan", "YILMAZ", "Y78969000", "TK900");
Yolcu yolcu3 = new Yolcu(103, "Emre", "HAN", "Y4567890", "TK234");

yolcular.AddRange(new[] {yolcu1, yolcu2, yolcu3});

List<Ucus> ucuslar =new();

Ucus ucus1 = new Ucus("TK302", "ANKARA", "İSTANBUL", 15, false);
Ucus ucus2 = new Ucus("TK900", "İZMİR" , "ANKARA", 15, true);
Ucus ucus3 = new Ucus("TK234", "MUĞLA", "TRABZON", 10, false);

ucuslar.AddRange(new[]{ucus1, ucus2, ucus3});

List<Bagaj> bagajlar = new();
Queue<Bagaj> guvenlikKuyrugu = new();
Stack<Bagaj> yuklenenBagajlar = new();

while (devamEt)
{
    System.Console.WriteLine("========================================");
    System.Console.WriteLine("    HAVALİMANI BAGAJ YÖNETİM SİSTEMİ    ");
    System.Console.WriteLine("========================================\n");
    System.Console.WriteLine("1. YOLCU KAYDET");
    System.Console.WriteLine("2. UÇUŞ OLUŞTUR");
    System.Console.WriteLine("3. BAGAJ KAYDET");
    System.Console.WriteLine("4. GÜVENLİK KONTROLÜ YAP");
    System.Console.WriteLine("5. GÜVENLİK KUYRUĞUNU GÖRÜNTÜLE");
    System.Console.WriteLine("6. UÇAĞA BAGAJ YÜKLE");
    System.Console.WriteLine("7. SON BAGAJ YÜKLEMESİNİ GERİ AL");
    System.Console.WriteLine("8. BAGAJ TRANSFER ET");
    System.Console.WriteLine("9. BAGAJ TESLİM ET");
    System.Console.WriteLine("10. KAYIP BAGAJ BİLDİR");
    System.Console.WriteLine("11. KAYIP BAGAJLARI LİSTELE");
    System.Console.WriteLine("12. BAGAJ SORGULA");
    System.Console.WriteLine("13. YOLCU BİLGİLERİNİ GÖRÜNTÜLE");
    System.Console.WriteLine("14. UÇUŞ BİLGİLERİNİ GÖRÜNTÜLE");
    System.Console.WriteLine("15. TÜM BAGAJLARI LİSTELE");
    System.Console.WriteLine("16. İSTATİSTİK VE RAPORLAR");
    System.Console.WriteLine("0. ÇIKIŞ");

    System.Console.Write("\nSEÇİMİNİZ: ");
    if (!int.TryParse(Console.ReadLine(), out int secimler))
    {
        System.Console.WriteLine("Lütfen menü için geçerli bir sayı girin!");
        continue;
    }

    switch (secimler)
    {
        case 1:
            System.Console.WriteLine("\n====== YOLCU KAYDI OLUŞTUR ======\n");

            System.Console.Write("Yolcu numarası girin: ");
            if (!int.TryParse(Console.ReadLine(), out int yolcuNumarasi) || yolcuNumarasi <= 0)
            {
                System.Console.WriteLine("0'dan büyük geçerli bir yolcu numarası girin.");
                continue;
            }

            System.Console.Write("Yolcu adı: ");
            string? yolcuAdi = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(yolcuAdi))
            {
                System.Console.WriteLine("Yolcu adı boş geçilmemeli!");
                continue;
            }

            System.Console.Write("Yolcu soyadı: ");
            string? yolcuSoyadi = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(yolcuSoyadi))
            {
                System.Console.WriteLine("Yolcu soyadı boş geçilmemeli!");
                continue;
            }

            System.Console.Write("Pasaport numarası: ");
            string? pasaportNumarasi = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(pasaportNumarasi))
            {
                System.Console.WriteLine("Pasaport numarası boş geçilmemeli!");
                continue;
            }

            System.Console.Write("Uçuş numarası: ");
            string? ucusNumarasi = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ucusNumarasi))
            {
                System.Console.WriteLine("Uçuş numarası boş geçilmemeli!");
                continue;
            }

            Yolcu yeniYolcu = new(
                yolcuNumarasi,
                yolcuAdi.Trim(),
                yolcuSoyadi.Trim(),
                pasaportNumarasi.Trim(),
                ucusNumarasi.Trim());

            yolcular.Add(yeniYolcu);
            System.Console.WriteLine("Yolcu başarıyla kaydedildi.");
            break;

        case 2:
            System.Console.WriteLine("\n======= UÇUŞ OLUŞTUR ======\n");

            System.Console.Write("Uçuş numarası: ");
            string? uNumarasi = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(uNumarasi))
            {
                System.Console.WriteLine("Uçuş numarası boş geçilmemeli!");
                continue;
            }

            if (ucuslar.Exists(u => string.Equals(u.UcusNumarasi, uNumarasi.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                System.Console.WriteLine("Bu uçuş numarası zaten kayıtlı.");
                continue;
            }

            System.Console.Write("Kalkış noktası: ");
            string? kalkisNoktasi = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(kalkisNoktasi))
            {
                System.Console.WriteLine("Kalkış noktası boş geçilmemeli!");
                continue;
            }

            System.Console.Write("Varış noktası: ");
            string? varisNoktasi = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(varisNoktasi))
            {
                System.Console.WriteLine("Varış noktası boş geçilmemeli!");
                continue;
            }

            System.Console.Write("Maksimum bagaj ağırlık kapasitesi (kg): ");
            if (!int.TryParse(Console.ReadLine(), out int maxBagajKapasitesi) || maxBagajKapasitesi <= 0)
            {
                System.Console.WriteLine("0'dan büyük geçerli bir kapasite girin.");
                continue;
            }

            System.Console.Write("Uçuş aktif mi? (E/H): ");
            string? durumGirdisi = Console.ReadLine()?.Trim().ToUpperInvariant();
            if (durumGirdisi != "E" && durumGirdisi != "H")
            {
                System.Console.WriteLine("Uçuş durumu için E veya H girin.");
                continue;
            }

            bool ucusDurum = durumGirdisi == "E";
            Ucus yeniUcus = new Ucus(
                uNumarasi.Trim(),
                kalkisNoktasi.Trim(),
                varisNoktasi.Trim(),
                maxBagajKapasitesi,
                ucusDurum);

            ucuslar.Add(yeniUcus);
            System.Console.WriteLine("Uçuş başarıyla kaydedildi.");
            break;

        case 3:
        System.Console.WriteLine("\n======= BAGAJ KAYDI =======\n");
        System.Console.Write("Yolcu numarası: ");
        if (!int.TryParse(Console.ReadLine(), out int arananYolcuNumarasi))
        {
        System.Console.WriteLine("Geçerli bir yolcu numarası girin.");
        break;
        }
        Yolcu? bulunanYolcu = null;
        foreach (Yolcu yolcu in yolcular)
        {
        if (yolcu.YolcuNumarasi == arananYolcuNumarasi)
        {
            bulunanYolcu = yolcu;
            break;
        }
        }
        if (bulunanYolcu == null)
        {
        System.Console.WriteLine("Bu numaraya kayıtlı yolcu bulunamadı.");
        break;
        }
        Ucus? bulunanUcus = null;
        foreach (Ucus ucus in ucuslar)
        {
        if (string.Equals(
            ucus.UcusNumarasi,
            bulunanYolcu.UcusNum,
            StringComparison.OrdinalIgnoreCase))
        {
            bulunanUcus = ucus;
            break;
        }
        }
        if (bulunanUcus == null)
        {
        System.Console.WriteLine("Yolcunun uçuşu sistemde bulunamadı.");
        break;
        }
        if (!bulunanUcus.UcusDurumu)
        {
        System.Console.WriteLine("Yolcunun uçuşu aktif değil.");
        break;
        }
        System.Console.WriteLine("Bagaj türünü seçin:");
        System.Console.WriteLine("1. Standart bagaj");
        System.Console.WriteLine("2. Kabin bagajı");
        System.Console.WriteLine("3. Özel bagaj");
        if (!int.TryParse(Console.ReadLine(), out int bagajSecim) ||
        bagajSecim < 1 || bagajSecim > 3)
       {
        System.Console.WriteLine("Bagaj türü için 1, 2 veya 3 girin.");
        break;
       }

       System.Console.Write("Bagaj ağırlığı (kg): ");
       if (!int.TryParse(Console.ReadLine(), out int bagajAgirlik) ||
        bagajAgirlik <= 0)
       {
        System.Console.WriteLine("Bagaj ağırlığı 0'dan büyük bir sayı olmalıdır.");
        break;
       }

       Bagaj yeniBagaj;
       switch (bagajSecim)
       {
        case 1:
            yeniBagaj = new StandartBagaj(
                bulunanYolcu.YolcuAd,
                bulunanYolcu.YolcuSoyad,
                bulunanUcus.UcusNumarasi,
                bagajAgirlik,
                bulunanUcus.VarisNoktasi,
                BagajDurumu.KontrolBekleniyor,
                "Kayıt bankosu");
            break;

        case 2:
            yeniBagaj = new KabinBagaji(
                bulunanYolcu.YolcuAd,
                bulunanYolcu.YolcuSoyad,
                bulunanUcus.UcusNumarasi,
                bagajAgirlik,
                bulunanUcus.VarisNoktasi,
                BagajDurumu.KontrolBekleniyor,
                "Kayıt bankosu");
            break;

        default:
            System.Console.Write("Özel bagaj türü (Spor ekipmanı / Müzik aleti): ");
            string ozelBagajTuru = Console.ReadLine()?.Trim() ?? "";

            if (!string.Equals(ozelBagajTuru, "Spor ekipmanı",
                    StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(ozelBagajTuru, "Müzik aleti",
                    StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Özel bagaj türü geçersiz.");
                continue;
            }

            yeniBagaj = new OzelBagaj(
                bulunanYolcu.YolcuAd,
                bulunanYolcu.YolcuSoyad,
                bulunanUcus.UcusNumarasi,
                bagajAgirlik,
                bulunanUcus.VarisNoktasi,
                BagajDurumu.KontrolBekleniyor,
                "Kayıt bankosu",
                ozelBagajTuru);
            break;
    }
    
    bagajlar.Add(yeniBagaj);
    bulunanYolcu.YolcuBagajlari.Add(yeniBagaj);
    guvenlikKuyrugu.Enqueue(yeniBagaj);

    System.Console.WriteLine($"Bagaj kaydedildi. Takip numarası: {yeniBagaj.BagajTakipNumarasi}");
    System.Console.WriteLine($"Bagaj ücreti: {yeniBagaj.UcretHesapla()} TL");

            break;

        case 4:
        System.Console.WriteLine("\n===== GÜVENLİK KONTROLÜ ====\n");
        if (guvenlikKuyrugu.Count == 0)
        {
            System.Console.WriteLine("Güvenlik kontrolü bekleyen bagaj yok!");
            break;
        }
        Bagaj kontrolEdilecekBagaj =guvenlikKuyrugu.Dequeue();
        if (kontrolEdilecekBagaj.GuvenlikKontrolu())
        {
            kontrolEdilecekBagaj.DurumGuncelle(BagajDurumu.KontroldenGecti.ToString());
            System.Console.WriteLine($"{kontrolEdilecekBagaj.BagajTakipNumarasi} kontrolden geçti.");
        }
        else
        {
            kontrolEdilecekBagaj.DurumGuncelle(BagajDurumu.KontroldenGecemedi.ToString());
            System.Console.WriteLine($"{kontrolEdilecekBagaj.BagajTakipNumarasi} kontrolden geçemedi.");
        }
            break;

        case 5:
        if (guvenlikKuyrugu.Count== 0)
        {
            System.Console.WriteLine("Güvenlik kuyruğu boş!");
            break;
        }
        System.Console.WriteLine("Güvenlik kontrolü bekleyen bagajlar: ");
        foreach (Bagaj bagaj in bagajlar)
        {
            System.Console.WriteLine(
                "Takip No: {bagaj.BagajTakipNumarasi} | " +
                $"Yolcu: {bagaj.YolcuAd} {bagaj.YolcuSoyad} | " +
                $"Durum: {bagaj.BagajDurum}");
        }

            break;

        case 6:
        System.Console.WriteLine("\n====== BAGAJ YÜKLE ======\n");

        System.Console.Write("Bagaj takip numarasını girin: ");
        string takipNo =Console.ReadLine()?.Trim()?? "";
        Bagaj? bulunanBagaj =null;
        foreach (Bagaj bagaj in bagajlar)
        {
            if (string.Equals(bagaj.BagajTakipNumarasi, takipNo, StringComparison.OrdinalIgnoreCase))
            {
                bulunanBagaj =bagaj;
                break;
            }
        }
        if (bulunanBagaj==null)
        {
            System.Console.WriteLine("Bu takip numarasıyla bagaj bulunamadı");
            break;
        }
        if (bulunanBagaj.BagajDurum != BagajDurumu.KontroldenGecti)
        {
            System.Console.WriteLine("Bagaj güvenlik kontrolünden geçmediği için yüklenemez.");
            break;
        }
        Ucus? bagajUcusu =null;
        foreach (Ucus ucus in ucuslar)
        {
            if (string.Equals(ucus.UcusNumarasi, bulunanBagaj.UcusNumarasi, StringComparison.OrdinalIgnoreCase))
            {
                bagajUcusu=ucus;
                break;
            }
        }
        if (bagajUcusu==null)
        {
            System.Console.WriteLine("Bagajın uçuşu bulunamadı.");
            break;
        }
        if (bagajUcusu.BagajYukle(bulunanBagaj))
        {
         bulunanBagaj.DurumGuncelle(BagajDurumu.UcagaYuklendi.ToString());
         bulunanBagaj.KonumGuncelle("Uçak");
         yuklenenBagajlar.Push(bulunanBagaj);   

         System.Console.WriteLine("Bagaj uçuşa yüklendi.");
        }
        else
        {
         System.Console.WriteLine("Uçuş kapasitesi yetersiz; bagaj yüklenemedi.");   
        }
            break;

        case 7:
        System.Console.WriteLine("\n====== SON BAGAJ YÜKLEMESİNİ GERİ AL =======\n");
        if (yuklenenBagajlar.Count == 0)
        {
            System.Console.WriteLine("Geri alınacak bagaj bulunamadı.");
            break;
        }

        Bagaj sonYuklenenBagaj = yuklenenBagajlar.Peek();
        Ucus? bagajinYukluOlduguUcus = null;

        foreach (Ucus ucus in ucuslar)
        {
             if (string.Equals(ucus.UcusNumarasi,sonYuklenenBagaj.UcusNumarasi,StringComparison.OrdinalIgnoreCase))
             {
                bagajinYukluOlduguUcus = ucus;
                break;
            }
        }
        if (bagajinYukluOlduguUcus == null)
        {
            System.Console.WriteLine("Bagajın yüklü olduğu uçuş bulunamadı.");
            break;
        }
        
        if (!bagajinYukluOlduguUcus.BagajCikar(sonYuklenenBagaj))
        {
            System.Console.WriteLine("Bagaj uçuşta bulunamadı; geri alma yapılamadı.");
            break;
        }

        yuklenenBagajlar.Pop();
        sonYuklenenBagaj.DurumGuncelle(
        BagajDurumu.KontroldenGecti.ToString());
        sonYuklenenBagaj.KonumGuncelle("Yükleme alanı");

        System.Console.WriteLine($"{sonYuklenenBagaj.BagajTakipNumarasi} için son yükleme geri alındı.");

            break;

        case 8:
        System.Console.WriteLine("\n====== BAGAJ TRANSFER ======\n");

        System.Console.Write("Bagaj takip numarasını girin: ");
        string BtakipNo =Console.ReadLine()?.Trim()?? "";

        Bagaj? arananBagaj =null;
        foreach (Bagaj bagaj in bagajlar)
        {
            if (string.Equals(bagaj.BagajTakipNumarasi, BtakipNo, StringComparison.OrdinalIgnoreCase))
            {
                arananBagaj =bagaj;
                break;
            }
        }
        if (arananBagaj==null)
        {
            System.Console.WriteLine("Bu takip numarasıyla bagaj bulunamadı");
            break;
        }
        if (arananBagaj.BagajDurum != BagajDurumu.UcagaYuklendi)
        {
            System.Console.WriteLine("Yalnızca uçağa yüklenmiş bagaj transfer edilebilir.");
            break;
        }
        System.Console.WriteLine("Yeni uçuş numarasını girin: ");
        
        string UcusNo = Console.ReadLine()?.Trim()?? "";

        Ucus? arananUcusNo =null;
        foreach (Ucus ucus in ucuslar)
        {
            if (string.Equals(ucus.UcusNumarasi, UcusNo, StringComparison.OrdinalIgnoreCase))
            {
                arananUcusNo =ucus;
                break;
            }
        }
        if (arananUcusNo == null)
        {
            System.Console.WriteLine("Yeni uçuş bulunamadı.");
            break;
        }
        if (!arananUcusNo.UcusDurumu)
        {
            System.Console.WriteLine("Yeni uçuş aktif değil.");
            break;
        }
        if (string.Equals(arananUcusNo.UcusNumarasi , arananUcusNo.UcusNumarasi, StringComparison.OrdinalIgnoreCase))
        {
            System.Console.WriteLine("Bagaj zaten bu uçakta.");
            break;
        }
        Ucus? eskiUcus=null;
        
          foreach (Ucus ucus in ucuslar)
          {
            if (string.Equals(ucus.UcusNumarasi, arananBagaj.UcusNumarasi, StringComparison.OrdinalIgnoreCase))
            {
                eskiUcus = ucus;
                break;
            }
          }
          if (eskiUcus==null)
          {
            System.Console.WriteLine("Bagajın mevcut uçuşu bulunamadı.");
            break;
          }
          if (!arananUcusNo.BagajYukle(arananBagaj))
          {
            System.Console.WriteLine("Yeni uçuşun kapasitesi yetersiz veya zaten bagaj yüklü.");
            break;
          }
          if (!eskiUcus.BagajCikar(arananBagaj))
          {
            arananUcusNo.BagajCikar(arananBagaj);
            System.Console.WriteLine("Eski uçuşta bagaj bulunamadığı için transfer iptal edildi.");
            break;
          }
          arananBagaj.UcusNumarasi = arananUcusNo.UcusNumarasi;
          arananBagaj.VarisNoktasi = arananUcusNo.VarisNoktasi;
          arananBagaj.KonumGuncelle ("Transfer alanı.");
          arananBagaj.DurumGuncelle(BagajDurumu.Transferde.ToString());

          System.Console.WriteLine("BAGAJ TRANSFER EDİLDİ...");

            break;
        case 9:

        System.Console.WriteLine("\n======== BAGAJ TESLİMİ ========\n");
        System.Console.Write("Bagaj takip numarası: ");
        string bagajTakip =Console.ReadLine()?.Trim()?? "";

        Bagaj? aranilanBagaj =null;
        foreach (Bagaj bagaj in bagajlar)
        {
            if (string.Equals(bagaj.BagajTakipNumarasi, bagajTakip, StringComparison.OrdinalIgnoreCase))
                {
                    aranilanBagaj = bagaj;
                    break;
                }
        }
        if (aranilanBagaj == null)
        {
            System.Console.WriteLine("Bu takip numarasıyla bagaj bulunamadı!..");
            break;
        }
        System.Console.Write("Yolcu numarası girin: ");
        if (!int.TryParse(Console.ReadLine(), out int arananYolcuNo))
        {
            System.Console.WriteLine("Geçerli bir yolcu numarası girin.");
            break;
        }
        foreach (Yolcu yolcu in yolcular)
        {
            if (yolcu.YolcuNumarasi == arananYolcuNo)
            {
                System.Console.WriteLine($"Yolcu numarası: {arananYolcuNo}");
            }
        }
        Yolcu? BulunanYolcu = null;
        foreach (Yolcu  yolcu in yolcular)
        {
            if (yolcu.YolcuNumarasi == arananYolcuNo)
            {
                BulunanYolcu = yolcu;
                break;
            }
        }
        if (BulunanYolcu == null)
        {
            System.Console.WriteLine("Bu numaraya kayıtlı yolcu bulunmamakta!...");
            break;
        }
        if (!BulunanYolcu.YolcuBagajlari.Contains(aranilanBagaj))
        {
            System.Console.WriteLine("Bu bagaj belirtilen yolcuya ait değil.");
            break;
        }
        if (aranilanBagaj.BagajDurum !=BagajDurumu.UcagaYuklendi && aranilanBagaj.BagajDurum != BagajDurumu.Transferde)
        {
            System.Console.WriteLine("Bagaj teslimedilebilri durumda değil!");
            break;
        }
        aranilanBagaj.DurumGuncelle(BagajDurumu.TeslimEdildi.ToString());
        aranilanBagaj.KonumGuncelle("Teslim Noktası");

        System.Console.WriteLine($"{aranilanBagaj.BagajTakipNumarasi} numaralı bagaj teslim edildi..");
            break;

        case 10:
        System.Console.WriteLine("\n======= KAYIP BAGAJ BİLDİRİMİ =======\n");
        System.Console.Write("Bagaj takip numarası: ");

        string kayipTakipNo = Console.ReadLine()?.Trim()?? "";
        Bagaj? kayipBagaj = null;
        foreach (Bagaj bagaj in bagajlar)
        {
            if (string.Equals(bagaj.BagajTakipNumarasi, kayipTakipNo, StringComparison.OrdinalIgnoreCase))
            {
                kayipBagaj = bagaj;
                break;
            }
        }
        if (kayipBagaj == null)
        {
            System.Console.WriteLine("Bu takip numarasına ait bagaj bulunamadı!..");
            break;
        }
        if (kayipBagaj.BagajDurum == BagajDurumu.TeslimEdildi)
        {
            System.Console.WriteLine("Bu takip numarasına ait bagaj teslim edildi!");
            break;
        }
        if (kayipBagaj.BagajDurum == BagajDurumu.Kayip)
        {
            System.Console.WriteLine("Bu bagaj zaten kayıp olarak bildirilmiş!");
            break;
        }
        kayipBagaj.DurumGuncelle(BagajDurumu.Kayip.ToString());
        System.Console.WriteLine("KAYIP BAGAJ BİLDİRİLDİ.");
        System.Console.WriteLine($"Son bilinen konum: {kayipBagaj.BagajKonum}");

            break;
        case 11:
        System.Console.WriteLine("\n======== KAYIP BAGAJLAR ========\n");

        bool kayipBagajlar = false;
        foreach (Bagaj bagaj in bagajlar)
        {
          if (bagaj.BagajDurum == BagajDurumu.Kayip)
          {
            bagaj.BilgileriGoster();
            System.Console.WriteLine("----------------------------------------");
            kayipBagajlar = true;
          } 
        }
        if (!kayipBagajlar)
        {
            System.Console.WriteLine("Kayıp bagajlar bulunmamakta!..");
        }
            break;

        case 12:
        System.Console.WriteLine("\n====== BAGAJ SORGULA ======\n");
        System.Console.Write("Sorgulamak istediğiniz bagaj numarası: ");
        string bNo = Console.ReadLine()?.Trim()?? "";
        Bagaj? bagajNumarasi = null;
        foreach (Bagaj bagaj in bagajlar)
        {
            if (string.Equals(bagaj.BagajTakipNumarasi, bNo, StringComparison.OrdinalIgnoreCase))
            {
                bagajNumarasi = bagaj;
                break;
            }
        }
        if (bagajNumarasi == null)
        {
            System.Console.WriteLine("Bu takip numarasıyla bulunan bagaj bulunmamakta!..");
            break;
        }
        bagajNumarasi.BilgileriGoster();
            break;

        case 13:

        System.Console.WriteLine("===== YOLCU BİLGİLERİNİ GÖRÜNTÜLE =====");
        bool YolcuBul= false;

        foreach (Yolcu yolcu in yolcular)
        {
              yolcu.BilgiGoster();
              System.Console.WriteLine("------------------------------------------");
              YolcuBul = true;  

        }
        if (!YolcuBul)
        {
            System.Console.WriteLine("Yolcu bilgisi bulunmamakta.");
        }
            break;

        case 14:
        System.Console.WriteLine("\n======== UÇUŞ BİLGİLERİNİ GÖRÜNTÜLE =========\n");
        if (ucuslar.Count == 0)
        {
            System.Console.WriteLine("Kayıtlı uçuş bulunmamakta!..");
            break;
        }
        foreach (Ucus ucus in ucuslar)
        {
            ucus.UcakBilgileri();
            System.Console.WriteLine("---------------------------------------------");
        }

            break;

        case 15:

        System.Console.WriteLine("\n========= TÜM BAGAJLARI LİSTELE =========\n");
        if (bagajlar.Count == 0)
        {
            System.Console.WriteLine("Bagaj bulunmamakta!..");
            break;
        }
        foreach (Bagaj bagaj in bagajlar)
        {
            bagaj.BilgileriGoster();
            System.Console.WriteLine("----------------------------------------------");
        }
            break;

        case 16:
        {

        System.Console.WriteLine("\n====== İSTATİSLİK VE RAPORLAR ======\n");
       
        System.Console.WriteLine($"Toplam yolcu sayısı: {yolcular.Count}");
        System.Console.WriteLine($"Toplam bagaj sayısı: {bagajlar.Count}");
        
        int toplamAgirlik = 0;
        decimal toplamGelir = 0;

        foreach (Bagaj bagaj in bagajlar)
        {
            toplamAgirlik += bagaj.BagajAgirligi;
            toplamGelir += bagaj.UcretHesapla();
        }

        System.Console.WriteLine($"Toplam bagaj ağırlığı: {toplamAgirlik} kg");
        System.Console.WriteLine($"Toplam bagaj geliri: {toplamGelir} TL");
        if (bagajlar.Count > 0)
        {
            decimal ortalamaAgirlik = (decimal)toplamAgirlik / bagajlar.Count;
            System.Console.WriteLine($"Ortalama bagaj ağırlığı: {ortalamaAgirlik:F2} kg");
        }
        else
        {
            System.Console.WriteLine("Ortalama ağırlık hesaplanamıyor; bagaj kaydı yok.");
        }

            if (bagajlar.Count == 0)
            {
                System.Console.WriteLine("En ağır bagaj bulunmamakta!..");
            }
            else
            {
                Bagaj enAgirBagaj= bagajlar[0];

                foreach (Bagaj bagaj in bagajlar)
                {
                    if (bagaj.BagajAgirligi > enAgirBagaj.BagajAgirligi)
                    {
                        enAgirBagaj = bagaj;
                    }
                }
                System.Console.WriteLine($"En ağır bagaj: {enAgirBagaj.BagajTakipNumarasi} - " + $"{enAgirBagaj.BagajAgirligi} kg");
            }

             int standartSayisi= 0;
             int kabinSayisi = 0;
             int ozelSayisi= 0;
             
            foreach (Bagaj bagaj in bagajlar)
            {
                if (bagaj is StandartBagaj)
                {
                    standartSayisi++;
                }
                else if (bagaj is KabinBagaji)
                {
                    kabinSayisi++;
                }
                else if (bagaj is OzelBagaj)
                {
                    ozelSayisi++;
                }
            }
            System.Console.WriteLine($"Standart bagaj: {standartSayisi}");
            System.Console.WriteLine($"Kabin bagajı: {kabinSayisi}");
            System.Console.WriteLine($"Özel bagaj: {ozelSayisi}");

            int kayipBagajSayisi= 0;

            foreach (Bagaj bagaj in bagajlar)
            {
                if (bagaj.BagajDurum == BagajDurumu.Kayip)
                {
                    kayipBagajSayisi++;
                }
            }
            System.Console.WriteLine($"Kayıp bagaj sayısı: {kayipBagajSayisi}");

            int teslimEdilenBagajSayisi = 0;
            int kontrolBekleyenBagajSayisi = 0;
            foreach (Bagaj bagaj in bagajlar)
            {
                if (bagaj.BagajDurum == BagajDurumu.TeslimEdildi)
                    teslimEdilenBagajSayisi++;
                if (bagaj.BagajDurum == BagajDurumu.KontrolBekleniyor)
                    kontrolBekleyenBagajSayisi++;
            }
            System.Console.WriteLine($"Teslim edilen bagaj sayısı: {teslimEdilenBagajSayisi}");
            System.Console.WriteLine($"Güvenlik kontrolü bekleyen bagaj sayısı: {kontrolBekleyenBagajSayisi}");

            System.Console.WriteLine("\nUçuş bazında kapasite kullanımı: ");
            if (ucuslar.Count == 0)
            {
                System.Console.WriteLine("Kayıtlı uçuş bulunmamakta.");
            }
            else
            {
                foreach (Ucus ucus in ucuslar)
                {
                    decimal kullanimOrani = (decimal)ucus.MevcutBagajAgirligi / ucus.MaxBagajKapasitesi * 100;
                    System.Console.WriteLine($"{ucus.UcusNumarasi}: {ucus.MevcutBagajAgirligi}/{ucus.MaxBagajKapasitesi} kg (%{kullanimOrani:F2})");
                }
            }

            if (yolcular.Count == 0)
            {
                System.Console.WriteLine("Bagajı en fazla olan yolcu: kayıtlı yolcu yok.");
            }
            else
            {
                Yolcu enCokBagajiOlanYolcu = yolcular[0];
                foreach (Yolcu yolcu in yolcular)
                {
                    if (yolcu.YolcuBagajlari.Count > enCokBagajiOlanYolcu.YolcuBagajlari.Count)
                    {
                        enCokBagajiOlanYolcu = yolcu;
                    }
                }
                System.Console.WriteLine($"En fazla bagajı olan yolcu: {enCokBagajiOlanYolcu.YolcuAd} {enCokBagajiOlanYolcu.YolcuSoyad} ({enCokBagajiOlanYolcu.YolcuBagajlari.Count} bagaj)");
            }
            break;
        }

        case 0:
            devamEt = false;
            System.Console.WriteLine("ÇIKIŞ YAPILIYOR...");
            if (!Console.IsInputRedirected)
            {
                Console.ReadKey();
            }
            break;

        default:
            System.Console.WriteLine("TANIMSIZ SEÇİM YAPTINIZ!");
            break;
    }
}

Console.ReadKey();
