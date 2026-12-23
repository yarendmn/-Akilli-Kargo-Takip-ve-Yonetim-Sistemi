using System;

namespace AkilliKargoSistemi;

public class StandartKargo : Kargo
{
    public StandartKargo(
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
        return 50 + (Agirlik * 10) + (Mesafe * 0.5);
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine("Kargo Türü      : Standart Kargo");
        base.BilgileriGoster();
    }
}
