using System;
using System.Collections.Generic;

namespace AkilliKargoSistemi;

public class Kurye
{
    private string _adSoyad = string.Empty;
    private string _hizmetBolgesi = string.Empty;
    private int _maksimumKapasite;
    private readonly List<Kargo> _kargolar = new List<Kargo>();

    public string KuryeNo { get; }

    public string AdSoyad
    {
        get => _adSoyad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ad ve soyad boş olamaz.", nameof(AdSoyad));

            _adSoyad = value.Trim();
        }
    }

    public string HizmetBolgesi
    {
        get => _hizmetBolgesi;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Hizmet bölgesi boş olamaz.", nameof(HizmetBolgesi));

            _hizmetBolgesi = value.Trim();
        }
    }

    public int MaksimumKapasite
    {
        get => _maksimumKapasite;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Maksimum kapasite pozitif olmalıdır.", nameof(MaksimumKapasite));

            _maksimumKapasite = value;
        }
    }

    public IReadOnlyList<Kargo> Kargolar => _kargolar.AsReadOnly();

    public Kurye(string kuryeNo, string adSoyad, string hizmetBolgesi, int maksimumKapasite)
    {
        if (string.IsNullOrWhiteSpace(kuryeNo))
            throw new ArgumentException("Kurye numarası boş olamaz.", nameof(kuryeNo));

        KuryeNo = kuryeNo.Trim();
        AdSoyad = adSoyad;
        HizmetBolgesi = hizmetBolgesi;
        MaksimumKapasite = maksimumKapasite;
    }

    public bool KargoyaSahipMi(string takipNumarasi)
    {
        foreach (Kargo kargo in _kargolar)
        {
            if (string.Equals(kargo.TakipNumarasi, takipNumarasi, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    public bool KargoEkle(Kargo kargo)
    {
        if (kargo == null)
            return false;

        if (kargo.Durum == Kargo.DurumTeslimEdildi)
            return false;

        if (KargoyaSahipMi(kargo.TakipNumarasi))
            return false;

        if (_kargolar.Count >= MaksimumKapasite)
            return false;

        _kargolar.Add(kargo);
        return true;
    }

    public bool KargoCikar(string takipNumarasi)
    {
        for (int i = 0; i < _kargolar.Count; i++)
        {
            if (string.Equals(_kargolar[i].TakipNumarasi, takipNumarasi, StringComparison.OrdinalIgnoreCase))
            {
                _kargolar.RemoveAt(i);
                return true;
            }
        }

        return false;
    }

    public void BilgileriGoster()
    {
        Console.WriteLine($"Kurye No        : {KuryeNo}");
        Console.WriteLine($"Ad Soyad        : {AdSoyad}");
        Console.WriteLine($"Hizmet Bölgesi  : {HizmetBolgesi}");
        Console.WriteLine($"Kapasite        : {_kargolar.Count} / {MaksimumKapasite}");
    }

    public void KargolariListele()
    {
        if (_kargolar.Count == 0)
        {
            Console.WriteLine("Bu kuryeye atanmış aktif kargo bulunmuyor.");
            return;
        }

        foreach (Kargo kargo in _kargolar)
        {
            Console.WriteLine("--------------------------------");
            kargo.BilgileriGoster();
        }

        Console.WriteLine("--------------------------------");
    }
}
