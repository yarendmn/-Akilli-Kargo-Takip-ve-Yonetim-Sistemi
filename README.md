# Akıllı Kargo Takip ve Yönetim Sistemi

Farklı kargo türlerinin oluşturulabildiği, gönderim ücretlerinin polimorfik olarak hesaplandığı, teslimat aşamalarının sıralı olarak takip edildiği ve kurye atama süreçlerinin yönetildiği C# konsol uygulaması.

## Özellikler

* **Kargo Yönetimi:** `StandartKargo`, `HizliKargo` ve `HassasKargo` türlerinde gönderi oluşturma ve takip numarasıyla arama.
* **Kapsülleme ve Doğrulama:** Takip numarasının sonradan değiştirilememesi, ağırlık/mesafe ve kurye kapasitesi için pozitif değer kontrolü.
* **Sıralı Durum Takibi:** Kargolar yalnızca belirlenen akış doğrultusunda ilerler; aşama atlanamaz ve teslim edilen kargonun durumu tekrar değiştirilemez.
* **Kurye ve Kapasite Kontrolü:** Kurye kapasitesi aşılamaz, aynı kargo birden fazla kuryeye atanamaz, teslim edilmiş kargolar atanamaz ve teslimat tamamlandığında kargo kuryenin aktif listesinden otomatik çıkarılır.
* **Sistem Raporu:** Yalnızca döngüler, koşullar ve matematiksel işlemler kullanılarak toplam kargo sayıları, teslimat geliri ve teslimat başarı oranı hesaplanır.

## Ücret Hesaplama Formülleri

| Kargo Türü | Formül | Ek Özellik |
| :--- | :--- | :--- |
| `StandartKargo` | `50 + (Ağırlık × 10) + (Mesafe × 0.5)` | — |
| `HizliKargo` | `100 + (Ağırlık × 15) + (Mesafe × 0.8)` | — |
| `HassasKargo` | `150 + (Ağırlık × 20) + (Mesafe × 0.6)` | `UrunAciklamasi` |

## Kargo Durum Akışı

```text
Kargo oluşturuldu → Şubede → Transfer merkezinde → Dağıtıma çıktı → Teslim edildi
```

## UML Sınıf Diyagramı

```mermaid
classDiagram
    class ITakipEdilebilir {
        <<interface>>
        +DurumGuncelle(yeniDurum: string) bool
        +DurumGoster() void
        +TeslimEt() bool
    }

    class Kargo {
        <<abstract>>
        +string TakipNumarasi
        +string GondericiAdi
        +string AliciAdi
        +string AliciAdresi
        +double Agirlik
        +double Mesafe
        +string Durum
        +UcretHesapla()* double
        +BilgileriGoster() void
        +DurumGuncelle(yeniDurum: string) bool
        +DurumGoster() void
        +TeslimEt() bool
    }

    class StandartKargo {
        +UcretHesapla() double
        +BilgileriGoster() void
    }

    class HizliKargo {
        +UcretHesapla() double
        +BilgileriGoster() void
    }

    class HassasKargo {
        +string UrunAciklamasi
        +UcretHesapla() double
        +BilgileriGoster() void
    }

    class Kurye {
        -List~Kargo~ _kargolar
        +string KuryeNo
        +string AdSoyad
        +string HizmetBolgesi
        +int MaksimumKapasite
        +IReadOnlyList~Kargo~ Kargolar
        +KargoyaSahipMi(takipNumarasi: string) bool
        +KargoEkle(kargo: Kargo) bool
        +KargoCikar(takipNumarasi: string) bool
        +BilgileriGoster() void
        +KargolariListele() void
    }

    class Program {
        +Main() void
    }

    ITakipEdilebilir <|.. Kargo
    Kargo <|-- StandartKargo
    Kargo <|-- HizliKargo
    Kargo <|-- HassasKargo
    Kurye "0..1" o-- "0..*" Kargo : aktif kargolar
    Program ..> Kargo : List~Kargo~
    Program ..> Kurye : List~Kurye~
```

> PlantUML kaynak dosyası proje dizinindeki `uml.puml` dosyasında yer almaktadır.

## Proje Yapısı

```text
AkilliKargoSistemi/
├── ITakipEdilebilir.cs   # Takip ve teslimat arayüzü
├── Kargo.cs              # Soyut temel kargo sınıfı ve durum yönetimi
├── StandartKargo.cs      # Standart kargo alt sınıfı
├── HizliKargo.cs         # Hızlı kargo alt sınıfı
├── HassasKargo.cs        # Hassas kargo alt sınıfı
├── Kurye.cs              # Kurye ve aktif kargo listesi yönetimi
├── Program.cs            # Konsol menüsü, atama ve sistem raporu
├── uml.puml              # PlantUML sınıf diyagramı
└── README.md             # Proje dokümantasyonu
```

## Kurulum ve Çalıştırma

### Gereksinimler
* .NET SDK (8.0 veya üzeri)

### Adımlar

```bash
git clone [https://github.com/yarendmn/-Akilli-Kargo-Takip-ve-Yonetim-Sistemi.git](https://github.com/yarendmn/-Akilli-Kargo-Takip-ve-Yonetim-Sistemi.git)
cd -Akilli-Kargo-Takip-ve-Yonetim-Sistemi/AkilliKargoSistemi
dotnet build
dotnet run
```

## Ana Menü İşlemleri

1. Yeni kargo oluştur
2. Kurye ekle
3. Tüm kargoları listele
4. Takip numarasıyla kargo ara
5. Kargo durumunu güncelle
6. Kuryeye kargo ata
7. Kuryenin kargolarını listele
8. Kargoyu teslim et
9. Teslim edilen kargoları listele
10. Sistem raporunu göster
0. Çıkış

## Kullanılan OOP Kavramları

* **Soyutlama (Abstraction):** `Kargo` abstract sınıfı ve `UcretHesapla()` abstract metodu.
* **Kalıtım (Inheritance):** `StandartKargo`, `HizliKargo` ve `HassasKargo` sınıflarının `Kargo` sınıfından türetilmesi.
* **Polimorfizm (Polymorphism):** `List<Kargo>` koleksiyonu üzerinden her alt sınıfın kendi `UcretHesapla()` ve `BilgileriGoster()` davranışını çalıştırması.
* **Arayüz (Interface):** `ITakipEdilebilir` arayüzünün `Kargo` tarafından uygulanması.
* **Kapsülleme (Encapsulation):** Salt okunur `TakipNumarasi` ve `KuryeNo`, kontrollü property'ler ve `IReadOnlyList<Kargo>` koruması.
