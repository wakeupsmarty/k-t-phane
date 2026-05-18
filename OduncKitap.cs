using System;

namespace KutuphaneLib
{
    // DERIVED CLASS — KiralikEv.cs'deki KiralikEv gibi
    public class OduncKitap : Kitap
    {
        // Sadece OduncKitap'a özel property'ler
        public int OduncSuresiGun { get; set; }  // kaç günlüğüne ödünç verilir
        public double GecikmeUcretiGunluk { get; set; } // gecikirse günlük ücret

        // Ödünç alındığında dolacak bilgiler
        public string OduncAlanKisi { get; private set; }  // private set — sadece içeriden değiştirilebilir
        public DateTime? TeslimTarihi { get; private set; } // ? = null olabilir (henüz ödünç verilmedi)
        public bool MevcutMu { get; private set; } = true;  // başlangıçta mevcut

        // -------------------------------------------------------
        // CONSTRUCTORS
        // -------------------------------------------------------
        public OduncKitap()
        {
        }

        public OduncKitap(string baslik, string yazar, int sayfaSayisi,
                          string tur, int oduncSuresiGun, double gecikmeUcretiGunluk)
            : base(baslik, yazar, sayfaSayisi, tur)
        {
            this.OduncSuresiGun = oduncSuresiGun;
            this.GecikmeUcretiGunluk = gecikmeUcretiGunluk;
        }

        // -------------------------------------------------------
        // ÖDÜNÇ VERME METODU
        // -------------------------------------------------------
        public bool OduncVer(string kisiAdi)
        {
            if (MevcutMu)
            {
                OduncAlanKisi = kisiAdi;
                TeslimTarihi = DateTime.Now.AddDays(OduncSuresiGun);
                MevcutMu = false;
                Log($"Ödünç verildi → {kisiAdi} | Teslim: {TeslimTarihi:dd/MM/yyyy}");
                return true;
            }
            else
            {
                Log($"Kitap mevcut değil! Şu an '{OduncAlanKisi}' üzerinde.");
                return false;
            }
        }

        // -------------------------------------------------------
        // İADE ETME METODU
        // -------------------------------------------------------
        public void IadeEt()
        {
            if (!MevcutMu)
            {
                // Gecikme kontrolü
                if (DateTime.Now > TeslimTarihi)
                {
                    int gecikmeGun = (int)(DateTime.Now - TeslimTarihi.Value).TotalDays;
                    double ucret = gecikmeGun * GecikmeUcretiGunluk;
                    Log($"GECİKMELİ İADE! {gecikmeGun} gün geç — Ücret: {ucret} TL");
                }
                else
                {
                    Log($"İade alındı — '{OduncAlanKisi}' zamanında teslim etti.");
                }

                OduncAlanKisi = null;
                TeslimTarihi = null;
                MevcutMu = true;
            }
            else
            {
                Log("Bu kitap zaten kütüphanede mevcut.");
            }
        }

        // -------------------------------------------------------
        // OVERRIDE
        // -------------------------------------------------------
        public override string KitapBilgileri()
        {
            string durum = MevcutMu
                ? "✅ Mevcut"
                : $"❌ Ödünçte ({OduncAlanKisi}) — Teslim: {TeslimTarihi:dd/MM/yyyy}";

            return $"{base.KitapBilgileri()}" +
                   $"\n   Süre   : {this.OduncSuresiGun} gün" +
                   $"\n   Gecikme: {this.GecikmeUcretiGunluk} TL/gün" +
                   $"\n   Durum  : {durum}" +
                   $"\n   Tür    : 📚 ÖDÜNÇ KİTAP";
        }
    }
}
