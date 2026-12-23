using System;

namespace AkilliKargoSistemi;

public class HizliKargo : Kargo
{
    public HizliKargo(
        string takipNumarasi,
        string gondericiAdi,
        string aliciAdi,
        string aliciAdresi,
        double agirlik,
        double mesafe)
        : base(takipNumarasi, gondericiAdi, aliciAdi, aliciAdresi, agirlik, mesafe)
    {
    }

    public override double UcretHesapla()
    {
        return 100 + (Agirlik * 15) + (Mesafe * 0.8);
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine("Kargo Türü      : Hızlı Kargo");
        base.BilgileriGoster();
    }
}
