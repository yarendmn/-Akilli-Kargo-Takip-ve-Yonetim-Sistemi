using System;
using System.Globalization;

namespace AkilliKargoSistemi;

public abstract class Kargo : ITakipEdilebilir
{
    public const string DurumOlusturuldu = "Kargo oluşturuldu";
    public const string DurumSubede = "Şubede";
    public const string DurumTransferMerkezinde = "Transfer merkezinde";
    public const string DurumDagitimaCikti = "Dağıtıma çıktı";
    public const string DurumTeslimEdildi = "Teslim edildi";

    private string _gondericiAdi = string.Empty;
    private string _aliciAdi = string.Empty;
    private string _aliciAdresi = string.Empty;
    private double _agirlik;
    private double _mesafe;

    public string TakipNumarasi { get; }

    public string GondericiAdi
    {
        get => _gondericiAdi;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Gönderici adı boş olamaz.", nameof(GondericiAdi));

            _gondericiAdi = value.Trim();
        }
    }

    public string AliciAdi
    {
        get => _aliciAdi;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Alıcı adı boş olamaz.", nameof(AliciAdi));

            _aliciAdi = value.Trim();
        }
    }

    public string AliciAdresi
    {
        get => _aliciAdresi;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Alıcı adresi boş olamaz.", nameof(AliciAdresi));

            _aliciAdresi = value.Trim();
        }
    }

    public double Agirlik
    {
        get => _agirlik;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Kargo ağırlığı pozitif olmalıdır.", nameof(Agirlik));

            _agirlik = value;
        }
    }

    public double Mesafe
    {
        get => _mesafe;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Gönderim mesafesi pozitif olmalıdır.", nameof(Mesafe));

            _mesafe = value;
        }
    }

    public string Durum { get; private set; }

    protected Kargo(
        string takipNumarasi,
        string gondericiAdi,
        string aliciAdi,
        string aliciAdresi,
        double agirlik,
        double mesafe)
    {
        if (string.IsNullOrWhiteSpace(takipNumarasi))
            throw new ArgumentException("Takip numarası boş olamaz.", nameof(takipNumarasi));

        TakipNumarasi = takipNumarasi.Trim();
        GondericiAdi = gondericiAdi;
        AliciAdi = aliciAdi;
        AliciAdresi = aliciAdresi;
        Agirlik = agirlik;
        Mesafe = mesafe;
        Durum = DurumOlusturuldu;
    }

    public abstract double UcretHesapla();

    public virtual void BilgileriGoster()
    {
        Console.WriteLine($"Takip Numarası  : {TakipNumarasi}");
        Console.WriteLine($"Gönderici Adı   : {GondericiAdi}");
        Console.WriteLine($"Alıcı Adı       : {AliciAdi}");
        Console.WriteLine($"Alıcı Adresi    : {AliciAdresi}");
        Console.WriteLine($"Ağırlık         : {Agirlik.ToString("0.##", CultureInfo.InvariantCulture)} kg");
        Console.WriteLine($"Mesafe          : {Mesafe.ToString("0.##", CultureInfo.InvariantCulture)} km");
        Console.WriteLine($"Durum           : {Durum}");
        Console.WriteLine($"Gönderim Ücreti : {UcretHesapla().ToString("0.##", CultureInfo.InvariantCulture)} TL");
    }

    public bool DurumGuncelle(string yeniDurum)
    {
        if (Durum == DurumTeslimEdildi)
        {
            Console.WriteLine("Hata: Teslim edilmiş kargonun durumu tekrar değiştirilemez.");
            return false;
        }

        string? beklenenDurum = null;

        if (Durum == DurumOlusturuldu)
        {
            beklenenDurum = DurumSubede;
        }
        else if (Durum == DurumSubede)
        {
            beklenenDurum = DurumTransferMerkezinde;
        }
        else if (Durum == DurumTransferMerkezinde)
        {
            beklenenDurum = DurumDagitimaCikti;
        }
        else if (Durum == DurumDagitimaCikti)
        {
            if (yeniDurum == DurumTeslimEdildi)
            {
                Console.WriteLine("Bilgi: Teslim işlemini tamamlamak için ana menüdeki '8. Kargoyu teslim et' seçeneğini kullanın.");
                return false;
            }

            Console.WriteLine($"Hata: '{Durum}' aşamasından '{yeniDurum}' aşamasına geçilemez.");
            return false;
        }

        if (yeniDurum != beklenenDurum)
        {
            Console.WriteLine($"Hata: Aşama atlanamaz veya geriye gidilemez! Mevcut durum: '{Durum}'. Sıradaki aşama: '{beklenenDurum}'.");
            return false;
        }

        Durum = yeniDurum;
        Console.WriteLine($"Kargo durumu güncellendi: {Durum}");
        return true;
    }

    public void DurumGoster()
    {
        Console.WriteLine($"[{TakipNumarasi}] Mevcut durum: {Durum}");
    }

    public bool TeslimEt()
    {
        if (Durum == DurumTeslimEdildi)
        {
            Console.WriteLine("Hata: Bu kargo zaten teslim edilmiş.");
            return false;
        }

        if (Durum != DurumDagitimaCikti)
        {
            Console.WriteLine($"Hata: Kargo teslim edilemez! Mevcut durum: '{Durum}'. Teslimat için kargonun '{DurumDagitimaCikti}' aşamasında olması gerekir.");
            return false;
        }

        Durum = DurumTeslimEdildi;
        Console.WriteLine($"Kargo teslim edildi: {TakipNumarasi}");
        return true;
    }
}
