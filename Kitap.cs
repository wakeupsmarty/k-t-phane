using System;
using System.IO;

namespace KutuphaneLib
{
    // BASE CLASS (Ana Sınıf) — Ev.cs'deki Ev class'ı gibi
    public class Kitap
    {
        // -------------------------------------------------------
        // STATIC FIELD — Kaç kitap oluşturuldu sayar (Ev.sayac gibi)
        // -------------------------------------------------------
        private static int sayac = 0;
        public static int Sayac { get => sayac; }

        // -------------------------------------------------------
        // FIELD'LAR (private — Encapsulation ilkesi)
        // -------------------------------------------------------
        private string baslik;
        private string yazar;
        private int sayfaSayisi;
        private string tur; // Roman, Bilim, Tarih vs.

        // -------------------------------------------------------
        // AUTO PROPERTY
        // -------------------------------------------------------
        public string ISBN { get; set; }

        // -------------------------------------------------------
        // EXPRESSION PROPERTY — Başlığı büyük harfle kaydeder
        // -------------------------------------------------------
        public string Baslik
        {
            get => baslik;
            set => baslik = value.ToUpper(); // Semt gibi — büyük harfe çevirir
        }

        // -------------------------------------------------------
        // FULL PROPERTY — Sayfa sayısını kontrol eder
        // -------------------------------------------------------
        public int SayfaSayisi
        {
            get
            {
                return sayfaSayisi;
            }
            set
            {
                if (value > 0)
                    sayfaSayisi = value;
                else
                {
                    sayfaSayisi = 1; // negatif gelirse 1 yap
                    Log("Geçersiz sayfa sayısı girildi");
                }
            }
        }

        // -------------------------------------------------------
        // CONSTRUCTORS (Yapıcı Metodlar)
        // -------------------------------------------------------

        // Default Constructor — parametresiz
        public Kitap()
        {
            sayac++;
        }

        // Parametreli Constructor — Constructor Overloading
        public Kitap(string baslik, string yazar, int sayfaSayisi, string tur)
        {
            sayac++;
            this.Baslik = baslik;       // this = kendi property'si
            this.yazar = yazar;
            this.SayfaSayisi = sayfaSayisi;
            this.tur = tur;
        }

        // -------------------------------------------------------
        // GET/SET METODLAR (Encapsulation — private field'lara erişim)
        // -------------------------------------------------------
        public void SetYazar(string yazar) => this.yazar = yazar;
        public string GetYazar() => this.yazar;

        public void SetTur(string tur) => this.tur = tur;
        public string GetTur() => this.tur;

        // -------------------------------------------------------
        // VIRTUAL METOD — Alt classlar override edebilir
        // -------------------------------------------------------
        public virtual string KitapBilgileri()
        {
            return $"📖 Başlık : {this.baslik}" +
                   $"\n   Yazar  : {this.yazar}" +
                   $"\n   Tür    : {this.tur}" +
                   $"\n   Sayfa  : {this.sayfaSayisi}";
        }

        // -------------------------------------------------------
        // LOG METODU — Ev.cs'deki Log() gibi (dosyaya yazar)
        // -------------------------------------------------------
        public void Log(string mesaj)
        {
            // Gerçek projede dosyaya yazılır, burada konsola yazıyoruz
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"   [LOG] {DateTime.Now:HH:mm:ss} — {mesaj}");
            Console.ResetColor();
        }
    }
}
