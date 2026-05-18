using System;
using KutuphaneLib;

namespace KutuphaneApp
{
    internal class Program
    {
        // -------------------------------------------------------
        // Tüm kitapları tutan dizi — Kitap[] hem SatılikKitap hem OduncKitap tutabilir
        // Bu POLYMORPHISM sayesinde mümkün!
        // -------------------------------------------------------
        static Kitap[] kitaplar = new Kitap[100];
        static int kitapSayisi = 0;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Başlangıçta birkaç kitap ekleyelim (Program.cs'deki gibi)
            kitaplar[kitapSayisi++] = new SatılikKitap("Suç ve Ceza", "Dostoyevski", 687, "Roman", 120, 5);
            kitaplar[kitapSayisi++] = new SatılikKitap("Savaş ve Barış", "Tolstoy", 1225, "Roman", 200, 3);
            kitaplar[kitapSayisi++] = new OduncKitap("Kısa Türkiye Tarihi", "Kemal Karpat", 450, "Tarih", 14, 2);
            kitaplar[kitapSayisi++] = new OduncKitap("Cosmos", "Carl Sagan", 365, "Bilim", 21, 1.5);

            // Ana menü döngüsü
            bool devam = true;
            while (devam)
            {
                devam = MenuGoster();
            }
        }

        // -------------------------------------------------------
        // MENÜ
        // -------------------------------------------------------
        static bool MenuGoster()
        {
            Console.Clear();
            BaslikYaz("📚 KÜTÜPHANE YÖNETİM SİSTEMİ");
            Console.WriteLine($"   Toplam kayıtlı kitap: {Kitap.Sayac}  (static Sayac)");
            Console.WriteLine();
            Console.WriteLine("   [1] Tüm Kitapları Listele      (Polymorphism)");
            Console.WriteLine("   [2] Sadece Satılık Kitaplar    (is operatörü)");
            Console.WriteLine("   [3] Sadece Ödünç Kitaplar      (is operatörü)");
            Console.WriteLine("   [4] Yeni Satılık Kitap Ekle    (SatılikKitap)");
            Console.WriteLine("   [5] Yeni Ödünç Kitap Ekle      (OduncKitap)");
            Console.WriteLine("   [6] Kitap Satın Al             (SatinAl metodu)");
            Console.WriteLine("   [7] Kitap Ödünç Ver            (OduncVer metodu)");
            Console.WriteLine("   [8] Kitap İade Al              (IadeEt metodu)");
            Console.WriteLine("   [9] Çıkış");
            Console.WriteLine();
            Console.Write("   Seçiminiz: ");

            string secim = Console.ReadLine();

            switch (secim)
            {
                case "1": TumKitaplariListele(); break;
                case "2": SatılikKitaplariListele(); break;
                case "3": OduncKitaplariListele(); break;
                case "4": SatılikKitapEkle(); break;
                case "5": OduncKitapEkle(); break;
                case "6": KitapSatinAl(); break;
                case "7": KitapOduncVer(); break;
                case "8": KitapIadeEt(); break;
                case "9": return false;
                default:
                    Console.WriteLine("\n   ❌ Geçersiz seçim!");
                    break;
            }

            Console.WriteLine("\n   [ENTER] Ana menüye dön...");
            Console.ReadLine();
            return true;
        }

        // -------------------------------------------------------
        // 1) TÜM KİTAPLARI LİSTELE
        // POLYMORPHISM: Aynı döngü hem SatılikKitap hem OduncKitap'ı doğru gösterir
        // -------------------------------------------------------
        static void TumKitaplariListele()
        {
            BaslikYaz("📋 TÜM KİTAPLAR");

            if (kitapSayisi == 0)
            {
                Console.WriteLine("   Henüz kitap yok.");
                return;
            }

            for (int i = 0; i < kitapSayisi; i++)
            {
                Console.WriteLine($"\n   ── Kitap #{i + 1} ──────────────────────────");
                // kitaplar[i] Kitap tipinde görünse de,
                // gerçekte SatılikKitap veya OduncKitap olabilir.
                // override sayesinde doğru KitapBilgileri() çalışır → POLYMORPHISM!
                Console.WriteLine("   " + kitaplar[i].KitapBilgileri().Replace("\n", "\n   "));
            }
        }

        // -------------------------------------------------------
        // 2) SATIŞLIK KİTAPLAR — "is" operatörü ile filtreleme
        // -------------------------------------------------------
        static void SatılikKitaplariListele()
        {
            BaslikYaz("🛒 SATIŞA SUNULAN KİTAPLAR");
            bool bulundu = false;

            for (int i = 0; i < kitapSayisi; i++)
            {
                if (kitaplar[i] is SatılikKitap)  // "is" operatörü — tip kontrolü
                {
                    SatılikKitap sk = (SatılikKitap)kitaplar[i]; // cast — tip dönüşümü
                    Console.WriteLine($"\n   ── #{i + 1} ──────────────────────");
                    Console.WriteLine("   " + sk.KitapBilgileri().Replace("\n", "\n   "));
                    bulundu = true;
                }
            }

            if (!bulundu) Console.WriteLine("   Satılık kitap bulunamadı.");
        }

        // -------------------------------------------------------
        // 3) ÖDÜNÇ KİTAPLAR — "is" operatörü ile filtreleme
        // -------------------------------------------------------
        static void OduncKitaplariListele()
        {
            BaslikYaz("📚 ÖDÜNÇ KİTAPLAR");
            bool bulundu = false;

            for (int i = 0; i < kitapSayisi; i++)
            {
                if (kitaplar[i] is OduncKitap) // is operatörü
                {
                    OduncKitap ok = (OduncKitap)kitaplar[i]; // cast
                    Console.WriteLine($"\n   ── #{i + 1} ──────────────────────");
                    Console.WriteLine("   " + ok.KitapBilgileri().Replace("\n", "\n   "));
                    bulundu = true;
                }
            }

            if (!bulundu) Console.WriteLine("   Ödünç kitap bulunamadı.");
        }

        // -------------------------------------------------------
        // 4) YENİ SATIŞLIK KİTAP EKLE — Constructor Overloading kullanımı
        // -------------------------------------------------------
        static void SatılikKitapEkle()
        {
            BaslikYaz("➕ YENİ SATIŞLIK KİTAP EKLE");

            Console.Write("   Başlık   : "); string baslik = Console.ReadLine();
            Console.Write("   Yazar    : "); string yazar = Console.ReadLine();
            Console.Write("   Sayfa    : "); int sayfa = int.Parse(Console.ReadLine());
            Console.Write("   Tür      : "); string tur = Console.ReadLine();
            Console.Write("   Fiyat(TL): "); double fiyat = double.Parse(Console.ReadLine());
            Console.Write("   Stok     : "); int stok = int.Parse(Console.ReadLine());

            // Parametreli Constructor — Ev projesindeki gibi
            var yeniKitap = new SatılikKitap(baslik, yazar, sayfa, tur, fiyat, stok);
            kitaplar[kitapSayisi++] = yeniKitap;

            Console.WriteLine($"\n   ✅ '{yeniKitap.Baslik}' sisteme eklendi. (Toplam: {Kitap.Sayac})");
        }

        // -------------------------------------------------------
        // 5) YENİ ÖDÜNÇ KİTAP EKLE
        // -------------------------------------------------------
        static void OduncKitapEkle()
        {
            BaslikYaz("➕ YENİ ÖDÜNÇ KİTAP EKLE");

            Console.Write("   Başlık          : "); string baslik = Console.ReadLine();
            Console.Write("   Yazar           : "); string yazar = Console.ReadLine();
            Console.Write("   Sayfa           : "); int sayfa = int.Parse(Console.ReadLine());
            Console.Write("   Tür             : "); string tur = Console.ReadLine();
            Console.Write("   Ödünç Süresi(gün): "); int sure = int.Parse(Console.ReadLine());
            Console.Write("   Gecikme (TL/gün): "); double gecikme = double.Parse(Console.ReadLine());

            var yeniKitap = new OduncKitap(baslik, yazar, sayfa, tur, sure, gecikme);
            kitaplar[kitapSayisi++] = yeniKitap;

            Console.WriteLine($"\n   ✅ '{yeniKitap.Baslik}' sisteme eklendi.");
        }

        // -------------------------------------------------------
        // 6) KİTAP SATIN AL
        // -------------------------------------------------------
        static void KitapSatinAl()
        {
            BaslikYaz("🛒 KİTAP SATIN AL");
            SatılikKitaplariListele();

            Console.Write("\n   Kitap numarası: "); 
            int no = int.Parse(Console.ReadLine()) - 1;

            if (no < 0 || no >= kitapSayisi)
            {
                Console.WriteLine("   ❌ Geçersiz numara!"); return;
            }

            if (kitaplar[no] is SatılikKitap sk) // "is" + cast — modern C# sözdizimi
            {
                Console.Write("   Kaç adet almak istiyorsunuz? ");
                int adet = int.Parse(Console.ReadLine());

                if (sk.SatinAl(adet))
                    Console.WriteLine($"   ✅ Satış tamamlandı! Toplam: {adet * sk.Fiyat} TL");
                else
                    Console.WriteLine("   ❌ Satış gerçekleşemedi.");
            }
            else
            {
                Console.WriteLine("   ❌ Bu kitap satılık değil, ödünç kitap!");
            }
        }

        // -------------------------------------------------------
        // 7) KİTAP ÖDÜNÇ VER
        // -------------------------------------------------------
        static void KitapOduncVer()
        {
            BaslikYaz("📤 KİTAP ÖDÜNÇ VER");
            OduncKitaplariListele();

            Console.Write("\n   Kitap numarası: ");
            int no = int.Parse(Console.ReadLine()) - 1;

            if (no < 0 || no >= kitapSayisi)
            {
                Console.WriteLine("   ❌ Geçersiz numara!"); return;
            }

            if (kitaplar[no] is OduncKitap ok)
            {
                Console.Write("   Ödünç alan kişi: ");
                string kisi = Console.ReadLine();

                if (ok.OduncVer(kisi))
                    Console.WriteLine($"   ✅ Kitap '{kisi}' adına kaydedildi.");
                else
                    Console.WriteLine("   ❌ Kitap şu an mevcut değil!");
            }
            else
            {
                Console.WriteLine("   ❌ Bu kitap ödünç kitap değil, satılık!");
            }
        }

        // -------------------------------------------------------
        // 8) KİTAP İADE AL
        // -------------------------------------------------------
        static void KitapIadeEt()
        {
            BaslikYaz("📥 KİTAP İADE AL");
            OduncKitaplariListele();

            Console.Write("\n   Kitap numarası: ");
            int no = int.Parse(Console.ReadLine()) - 1;

            if (no < 0 || no >= kitapSayisi)
            {
                Console.WriteLine("   ❌ Geçersiz numara!"); return;
            }

            if (kitaplar[no] is OduncKitap ok)
            {
                ok.IadeEt();
                Console.WriteLine("   ✅ İade işlemi tamamlandı.");
            }
            else
            {
                Console.WriteLine("   ❌ Bu kitap ödünç kitap değil!");
            }
        }

        // -------------------------------------------------------
        // YARDIMCI METOD — Başlık yazdırır
        // -------------------------------------------------------
        static void BaslikYaz(string baslik)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"   ═══════════════════════════════════════");
            Console.WriteLine($"   {baslik}");
            Console.WriteLine($"   ═══════════════════════════════════════");
            Console.ResetColor();
            Console.WriteLine();
        }
    }
}
