using System;

namespace KutuphaneLib
{
    // DERIVED CLASS — SatilikEv.cs'deki SatilikEv gibi
    // ":" ile Kitap'tan miras alıyoruz
    public class SatılikKitap : Kitap
    {
        // Sadece SatılikKitap'a özel property
        public double Fiyat { get; set; }
        public int StokAdedi { get; set; }

        // -------------------------------------------------------
        // DEFAULT CONSTRUCTOR
        // -------------------------------------------------------
        public SatılikKitap()
        {
            // Kitap() otomatik çağrılır (sayac++ olur)
        }

        // -------------------------------------------------------
        // PARAMETRELİ CONSTRUCTOR
        // ": base(...)" → Kitap'ın constructor'ını çağırır
        // -------------------------------------------------------
        public SatılikKitap(string baslik, string yazar, int sayfaSayisi,
                             string tur, double fiyat, int stokAdedi)
            : base(baslik, yazar, sayfaSayisi, tur) // önce Kitap'ın constructor'ı çalışır
        {
            this.Fiyat = fiyat;
            this.StokAdedi = stokAdedi;
        }

        // -------------------------------------------------------
        // SATIN ALMA METODU
        // -------------------------------------------------------
        public bool SatinAl(int adet)
        {
            if (StokAdedi >= adet)
            {
                StokAdedi -= adet;
                Log($"Satış yapıldı: {adet} adet — Kalan stok: {StokAdedi}");
                return true;
            }
            else
            {
                Log($"Yetersiz stok! Mevcut: {StokAdedi}, İstenen: {adet}");
                return false;
            }
        }

        // -------------------------------------------------------
        // OVERRIDE — Kitap'taki virtual metodu ezip yeniden yazar
        // base.KitapBilgileri() → üst class'ın metodunu çağırır, üstüne ekler
        // -------------------------------------------------------
        public override string KitapBilgileri()
        {
            return $"{base.KitapBilgileri()}" +
                   $"\n   Fiyat  : {this.Fiyat} TL" +
                   $"\n   Stok   : {this.StokAdedi} adet" +
                   $"\n   Tür    : 🛒 SATIŞA SUNULMUŞ";
        }
    }
}
