using System;

namespace AkilliKargoSistemi;

public class HassasKargo : Kargo
{
    private string _urunAciklamasi = string.Empty;

    public string UrunAciklamasi
    {
        get => _urunAciklamasi;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ürün açıklaması boş olamaz.", nameof(UrunAciklamasi));

            _urunAciklamasi = value.Trim();
        }
    }

    public HassasKargo(
        string takipNumarasi,
        string gondericiAdi,
        string aliciAdi,
        string aliciAdresi,
        double agirlik,
        double mesafe,
        string urunAciklamasi)
        : base(takipNumarasi, gondericiAdi, aliciAdi, aliciAdresi, agirlik, mesafe)
    {
        UrunAciklamasi = urunAciklamasi;
    }

    public override double UcretHesapla()
    {
        return 150 + (Agirlik * 20) + (Mesafe * 0.6);
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine("Kargo Türü      : Hassas Kargo");
        base.BilgileriGoster();
        Console.WriteLine($"Ürün Açıklaması : {UrunAciklamasi}");
    }
}
