using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace AkilliKargoSistemi;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        List<Kargo> kargolar = new List<Kargo>();
        List<Kurye> kuryeler = new List<Kurye>();

        bool calisiyor = true;

        while (calisiyor)
        {
            MenuGoster();
            Console.Write("Seçiminiz: ");
            string secim = Console.ReadLine()?.Trim() ?? string.Empty;
            Console.WriteLine();

            switch (secim)
            {
                case "1":
                    YeniKargoOlustur(kargolar);
                    break;
                case "2":
                    KuryeEkle(kuryeler);
                    break;
                case "3":
                    TumKargolariListele(kargolar);
                    break;
                case "4":
                    TakipNumarasiylaAra(kargolar, kuryeler);
                    break;
                case "5":
                    KargoDurumGuncelle(kargolar);
                    break;
                case "6":
                    KuryeyeAtamaEkrani(kargolar, kuryeler);
                    break;
                case "7":
                    KuryeninKargolariniListele(kuryeler);
                    break;
                case "8":
                    KargoTeslimEt(kargolar, kuryeler);
                    break;
                case "9":
                    TeslimEdilenleriListele(kargolar);
                    break;
                case "10":
                    SistemRaporuGoster(kargolar, kuryeler);
                    break;
                case "0":
                    calisiyor = false;
                    Console.WriteLine("Sistemden çıkılıyor...");
                    break;
                default:
                    Console.WriteLine("Hata: Geçersiz seçim yaptınız. Lütfen 0 ile 10 arasında bir değer girin.");
                    break;
            }

            if (calisiyor)
            {
                Console.WriteLine();
            }
        }
    }

    private static void MenuGoster()
    {
        Console.WriteLine("===== AKILLI KARGO YÖNETİM SİSTEMİ =====");
        Console.WriteLine();
        Console.WriteLine("1. Yeni kargo oluştur");
        Console.WriteLine("2. Kurye ekle");
        Console.WriteLine("3. Tüm kargoları listele");
        Console.WriteLine("4. Takip numarasıyla kargo ara");
        Console.WriteLine("5. Kargo durumunu güncelle");
        Console.WriteLine("6. Kuryeye kargo ata");
        Console.WriteLine("7. Kuryenin kargolarını listele");
        Console.WriteLine("8. Kargoyu teslim et");
        Console.WriteLine("9. Teslim edilen kargoları listele");
        Console.WriteLine("10. Sistem raporunu göster");
        Console.WriteLine("0. Çıkış");
        Console.WriteLine();
    }

    private static void YeniKargoOlustur(List<Kargo> kargolar)
    {
        Console.WriteLine("Kargo türü seçin:");
        Console.WriteLine("1. Standart Kargo");
        Console.WriteLine("2. Hızlı Kargo");
        Console.WriteLine("3. Hassas Kargo");
        string tur = OkuMetin("Tür: ");

        if (tur != "1" && tur != "2" && tur != "3")
        {
            Console.WriteLine("Hata: Geçersiz kargo türü.");
            return;
        }

        string takipNo = OkuMetin("Takip numarası: ");
        if (KargoBul(kargolar, takipNo) != null)
        {
            Console.WriteLine("Hata: Bu takip numarasına sahip bir kargo zaten mevcut.");
            return;
        }

        string gonderici = OkuMetin("Gönderici adı: ");
        string alici = OkuMetin("Alıcı adı: ");
        string adres = OkuMetin("Alıcı adresi: ");
        double agirlik = OkuPozitifDouble("Kargo ağırlığı (kg): ");
        double mesafe = OkuPozitifDouble("Gönderim mesafesi (km): ");

        try
        {
            Kargo yeniKargo;

            if (tur == "1")
            {
                yeniKargo = new StandartKargo(takipNo, gonderici, alici, adres, agirlik, mesafe);
            }
            else if (tur == "2")
            {
                yeniKargo = new HizliKargo(takipNo, gonderici, alici, adres, agirlik, mesafe);
            }
            else
            {
                string urunAciklamasi = OkuMetin("Ürün açıklaması: ");
                yeniKargo = new HassasKargo(takipNo, gonderici, alici, adres, agirlik, mesafe, urunAciklamasi);
            }

            kargolar.Add(yeniKargo);
            Console.WriteLine($"Kargo başarıyla oluşturuldu. Hesaplanan ücret: {yeniKargo.UcretHesapla().ToString("0.##", CultureInfo.InvariantCulture)} TL");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Hata: {ex.Message}");
        }
    }

    private static void KuryeEkle(List<Kurye> kuryeler)
    {
        string kuryeNo = OkuMetin("Kurye numarası: ");
        if (KuryeBul(kuryeler, kuryeNo) != null)
        {
            Console.WriteLine("Hata: Bu kurye numarasına sahip bir kurye zaten mevcut.");
            return;
        }

        string adSoyad = OkuMetin("Ad ve soyad: ");
        string bolge = OkuMetin("Hizmet bölgesi: ");
        int kapasite = OkuPozitifInt("Maksimum taşıma kapasitesi (kargo adedi): ");

        try
        {
            Kurye yeniKurye = new Kurye(kuryeNo, adSoyad, bolge, kapasite);
            kuryeler.Add(yeniKurye);
            Console.WriteLine($"Kurye eklendi: {yeniKurye.AdSoyad} ({yeniKurye.KuryeNo})");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Hata: {ex.Message}");
        }
    }

    private static void TumKargolariListele(List<Kargo> kargolar)
    {
        if (kargolar.Count == 0)
        {
            Console.WriteLine("Sistemde kayıtlı kargo bulunmuyor.");
            return;
        }

        Console.WriteLine("===== TÜM KARGOLAR =====");
        foreach (Kargo kargo in kargolar)
        {
            Console.WriteLine("--------------------------------");
            kargo.BilgileriGoster();
        }
        Console.WriteLine("--------------------------------");
    }

    private static void TakipNumarasiylaAra(List<Kargo> kargolar, List<Kurye> kuryeler)
    {
        string takipNo = OkuMetin("Takip numarası: ");
        Kargo? bulunan = KargoBul(kargolar, takipNo);

        if (bulunan == null)
        {
            Console.WriteLine("Hata: Girilen takip numarasına ait kargo bulunamadı.");
            return;
        }

        Console.WriteLine("--------------------------------");
        bulunan.BilgileriGoster();
        bulunan.DurumGoster();

        Kurye? atananKurye = KargonunKuryesiniBul(kuryeler, bulunan.TakipNumarasi);
        if (atananKurye != null)
        {
            Console.WriteLine($"Atanan Kurye    : {atananKurye.AdSoyad} ({atananKurye.KuryeNo})");
        }
        else
        {
            Console.WriteLine("Atanan Kurye    : Aktif kurye atanmamış");
        }

        Console.WriteLine("--------------------------------");
    }

    private static void KargoDurumGuncelle(List<Kargo> kargolar)
    {
        string takipNo = OkuMetin("Takip numarası: ");
        Kargo? kargo = KargoBul(kargolar, takipNo);

        if (kargo == null)
        {
            Console.WriteLine("Hata: Kargo bulunamadı.");
            return;
        }

        kargo.DurumGoster();
        Console.WriteLine("Yeni durum seçin:");
        Console.WriteLine($"1. {Kargo.DurumOlusturuldu}");
        Console.WriteLine($"2. {Kargo.DurumSubede}");
        Console.WriteLine($"3. {Kargo.DurumTransferMerkezinde}");
        Console.WriteLine($"4. {Kargo.DurumDagitimaCikti}");
        Console.WriteLine($"5. {Kargo.DurumTeslimEdildi}");

        string secim = OkuMetin("Durum seçimi: ");
        string? yeniDurum = secim switch
        {
            "1" => Kargo.DurumOlusturuldu,
            "2" => Kargo.DurumSubede,
            "3" => Kargo.DurumTransferMerkezinde,
            "4" => Kargo.DurumDagitimaCikti,
            "5" => Kargo.DurumTeslimEdildi,
            _ => null
        };

        if (yeniDurum == null)
        {
            Console.WriteLine("Hata: Geçersiz durum seçimi.");
            return;
        }

        kargo.DurumGuncelle(yeniDurum);
    }

    private static void KuryeyeAtamaEkrani(List<Kargo> kargolar, List<Kurye> kuryeler)
    {
        string takipNo = OkuMetin("Atanacak kargonun takip numarası: ");
        Kargo? kargo = KargoBul(kargolar, takipNo);

        if (kargo == null)
        {
            Console.WriteLine("Hata: Kargo bulunamadı.");
            return;
        }

        string kuryeNo = OkuMetin("Kurye numarası: ");
        Kurye? kurye = KuryeBul(kuryeler, kuryeNo);

        if (kurye == null)
        {
            Console.WriteLine("Hata: Kurye bulunamadı.");
            return;
        }

        KuryeyeKargoAta(kargo, kurye, kuryeler);
    }

    private static bool KuryeyeKargoAta(Kargo kargo, Kurye hedefKurye, List<Kurye> tumKuryeler)
    {
        if (kargo.Durum == Kargo.DurumTeslimEdildi)
        {
            Console.WriteLine("Hata: Teslim edilmiş kargolar kuryeye atanamaz.");
            return false;
        }

        Kurye? mevcutKurye = KargonunKuryesiniBul(tumKuryeler, kargo.TakipNumarasi);
        if (mevcutKurye != null)
        {
            Console.WriteLine($"Hata: Bu kargo zaten '{mevcutKurye.AdSoyad} ({mevcutKurye.KuryeNo})' adlı kuryeye atanmış.");
            return false;
        }

        if (!hedefKurye.KargoEkle(kargo))
        {
            Console.WriteLine($"Hata: '{hedefKurye.AdSoyad}' adlı kuryenin maksimum kapasitesi dolu ({hedefKurye.MaksimumKapasite}/{hedefKurye.MaksimumKapasite}).");
            return false;
        }

        Console.WriteLine($"Kargo ({kargo.TakipNumarasi}) başarıyla '{hedefKurye.AdSoyad}' adlı kuryeye atandı.");
        return true;
    }

    private static void KuryeninKargolariniListele(List<Kurye> kuryeler)
    {
        string kuryeNo = OkuMetin("Kurye numarası: ");
        Kurye? kurye = KuryeBul(kuryeler, kuryeNo);

        if (kurye == null)
        {
            Console.WriteLine("Hata: Kurye bulunamadı.");
            return;
        }

        kurye.BilgileriGoster();
        kurye.KargolariListele();
    }

    private static void KargoTeslimEt(List<Kargo> kargolar, List<Kurye> kuryeler)
    {
        string takipNo = OkuMetin("Teslim edilecek kargonun takip numarası: ");
        Kargo? kargo = KargoBul(kargolar, takipNo);

        if (kargo == null)
        {
            Console.WriteLine("Hata: Kargo bulunamadı.");
            return;
        }

        bool teslimBasarili = kargo.TeslimEt();
        if (!teslimBasarili)
            return;

        foreach (Kurye kurye in kuryeler)
        {
            if (kurye.KargoCikar(kargo.TakipNumarasi))
            {
                Console.WriteLine($"Kargo, '{kurye.AdSoyad} ({kurye.KuryeNo})' adlı kuryenin aktif listesinden çıkarıldı.");
                break;
            }
        }
    }

    private static void TeslimEdilenleriListele(List<Kargo> kargolar)
    {
        int sayac = 0;

        Console.WriteLine("===== TESLİM EDİLEN KARGOLAR =====");
        foreach (Kargo kargo in kargolar)
        {
            if (kargo.Durum == Kargo.DurumTeslimEdildi)
            {
                Console.WriteLine("--------------------------------");
                kargo.BilgileriGoster();
                sayac++;
            }
        }

        if (sayac == 0)
        {
            Console.WriteLine("Henüz teslim edilen kargo bulunmuyor.");
        }
        else
        {
            Console.WriteLine("--------------------------------");
        }
    }

    private static void SistemRaporuGoster(List<Kargo> kargolar, List<Kurye> kuryeler)
    {
        int toplamKargo = 0;
        int standartSayisi = 0;
        int hizliSayisi = 0;
        int hassasSayisi = 0;
        int teslimEdilen = 0;
        int bekleyen = 0;
        int aktifKurye = 0;
        double toplamGelir = 0;

        foreach (Kargo kargo in kargolar)
        {
            toplamKargo++;

            if (kargo is StandartKargo)
            {
                standartSayisi++;
            }
            else if (kargo is HizliKargo)
            {
                hizliSayisi++;
            }
            else if (kargo is HassasKargo)
            {
                hassasSayisi++;
            }

            if (kargo.Durum == Kargo.DurumTeslimEdildi)
            {
                teslimEdilen++;
                toplamGelir += kargo.UcretHesapla();
            }
            else
            {
                bekleyen++;
            }
        }

        foreach (Kurye kurye in kuryeler)
        {
            aktifKurye++;
        }

        double basariOrani = toplamKargo > 0 ? (double)teslimEdilen / toplamKargo * 100 : 0;

        Console.WriteLine("===== SİSTEM RAPORU =====");
        Console.WriteLine();
        Console.WriteLine($"Toplam kargo sayısı     : {toplamKargo}");
        Console.WriteLine($"Standart kargo sayısı   : {standartSayisi}");
        Console.WriteLine($"Hızlı kargo sayısı      : {hizliSayisi}");
        Console.WriteLine($"Hassas kargo sayısı     : {hassasSayisi}");
        Console.WriteLine($"Teslim edilen kargo     : {teslimEdilen}");
        Console.WriteLine($"Bekleyen kargo          : {bekleyen}");
        Console.WriteLine($"Aktif kurye sayısı      : {aktifKurye}");
        Console.WriteLine($"Toplam teslimat geliri  : {toplamGelir.ToString("0.##", CultureInfo.InvariantCulture)} TL");
        Console.WriteLine($"Teslimat başarı oranı   : %{basariOrani.ToString("0.00", CultureInfo.InvariantCulture)}");
    }

    private static Kargo? KargoBul(List<Kargo> kargolar, string takipNo)
    {
        foreach (Kargo kargo in kargolar)
        {
            if (string.Equals(kargo.TakipNumarasi, takipNo, StringComparison.OrdinalIgnoreCase))
                return kargo;
        }

        return null;
    }

    private static Kurye? KuryeBul(List<Kurye> kuryeler, string kuryeNo)
    {
        foreach (Kurye kurye in kuryeler)
        {
            if (string.Equals(kurye.KuryeNo, kuryeNo, StringComparison.OrdinalIgnoreCase))
                return kurye;
        }

        return null;
    }

    private static Kurye? KargonunKuryesiniBul(List<Kurye> kuryeler, string takipNo)
    {
        foreach (Kurye kurye in kuryeler)
        {
            if (kurye.KargoyaSahipMi(takipNo))
                return kurye;
        }

        return null;
    }

    private static string OkuMetin(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            string giris = Console.ReadLine()?.Trim() ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(giris))
                return giris;

            Console.WriteLine("Hata: Bu alan boş bırakılamaz.");
        }
    }

    private static double OkuPozitifDouble(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            string giris = (Console.ReadLine()?.Trim() ?? string.Empty).Replace(',', '.');

            if (double.TryParse(giris, NumberStyles.Float, CultureInfo.InvariantCulture, out double deger) && deger > 0)
                return deger;

            Console.WriteLine("Hata: Pozitif bir sayısal değer girin.");
        }
    }

    private static int OkuPozitifInt(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            string giris = Console.ReadLine()?.Trim() ?? string.Empty;

            if (int.TryParse(giris, out int deger) && deger > 0)
                return deger;

            Console.WriteLine("Hata: Pozitif bir tam sayı girin.");
        }
    }
}

