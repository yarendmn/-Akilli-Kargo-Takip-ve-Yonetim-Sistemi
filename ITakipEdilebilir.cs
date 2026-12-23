namespace AkilliKargoSistemi;

public interface ITakipEdilebilir
{
    bool DurumGuncelle(string yeniDurum);
    void DurumGoster();
    bool TeslimEt();
}
