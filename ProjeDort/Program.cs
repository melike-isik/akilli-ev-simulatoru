using System;
using System.Collections.Generic;
using System.IO;

interface IAyarlanabilir
{
    string AyarAciklamasi { get; }

    string AyarDurumu { get; }

    bool Ayarla(int deger);
}

interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}

interface IKayitServisi
{
    void Kaydet(string islem);
    List<string> GecmisiOku();
}

interface ISenaryo
{
    string Ad { get; }
    void Calistir(CihazYoneticisi yonetici);
}

class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine("Bildirim: " + mesaj);
    }
}

// dosyaya kayit ve gecmis okuma islemleri
class DosyaKayitServisi : IKayitServisi
{
    private readonly string dosyaYolu;

    public DosyaKayitServisi(string dosyaYolu)
    {
        this.dosyaYolu = dosyaYolu;
    }

    public void Kaydet(string islem)
    {
        string satir = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss")
            + " - " + islem + Environment.NewLine;

        try
        {
            // dosyanin sonuna ekler
            File.AppendAllText(dosyaYolu, satir);
        }
        catch (Exception hata)
        {
            Console.WriteLine("Kayit yazilamadi: " + hata.Message);
        }
    }

    public List<string> GecmisiOku()
    {
        List<string> kayitlar = new List<string>();

        if (!File.Exists(dosyaYolu))
        {
            return kayitlar;
        }

        try
        {
            foreach (string satir in File.ReadAllLines(dosyaYolu))
            {
                if (satir.Trim() != "")
                {
                    kayitlar.Add(satir);
                }
            }
        }
        catch (Exception hata)
        {
            Console.WriteLine("Kayitlar okunamadi: " + hata.Message);
        }

        return kayitlar;
    }
}

enum CihazTuru
{
    Lamba,
    Klima,
    GuvenlikSistemi
}

abstract class Cihaz
{
    public int Kimlik { get; }
    public string Ad { get; }
    public bool AcikMi { get; private set; }

    public abstract CihazTuru Tur { get; }

    public Cihaz(int kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public void Ac()
    {
        AcikMi = true;
    }

    public void Kapat()
    {
        AcikMi = false;
    }

    public virtual void BilgileriGoster()
    {
        Console.WriteLine("Kimlik: " + Kimlik);
        Console.WriteLine("Ad: " + Ad);
        Console.WriteLine("Tur: " + Tur);

        if (AcikMi)
        {
            Console.WriteLine("Durum: Acik");
        }
        else
        {
            Console.WriteLine("Durum: Kapali");
        }
    }
}

class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklik { get; private set; }

    public Lamba(int kimlik, string ad)
        : base(kimlik, ad)
    {
        Parlaklik = 50;
    }

    public override CihazTuru Tur
    {
        get { return CihazTuru.Lamba; }
    }

    public string AyarAciklamasi
    {
        get { return "Parlaklik (1-100)"; }
    }

    public string AyarDurumu
    {
        get { return "parlakligi %" + Parlaklik; }
    }

    public bool Ayarla(int deger)
    {
        if (!AcikMi)
        {
            return false;
        }

        if (deger < 1 || deger > 100)
        {
            return false;
        }

        Parlaklik = deger;
        return true;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine("Parlaklik: %" + Parlaklik);
    }
}

class Klima : Cihaz, IAyarlanabilir
{
    public int HedefSicaklik { get; private set; }

    public Klima(int kimlik, string ad)
        : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }

    public override CihazTuru Tur
    {
        get { return CihazTuru.Klima; }
    }

    public string AyarAciklamasi
    {
        get { return "Sicaklik (16-30)"; }
    }

    public string AyarDurumu
    {
        get { return "hedef sicakligi " + HedefSicaklik + " C"; }
    }

    public bool Ayarla(int deger)
    {
        if (!AcikMi)
        {
            return false;
        }

        if (deger < 16 || deger > 30)
        {
            return false;
        }

        HedefSicaklik = deger;
        return true;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine("Hedef sicaklik: " + HedefSicaklik + " C");
    }
}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(int kimlik, string ad)
        : base(kimlik, ad)
    {
    }

    public override CihazTuru Tur
    {
        get { return CihazTuru.GuvenlikSistemi; }
    }
}

class CihazYoneticisi
{
    private readonly List<Cihaz> cihazlar;
    private readonly IBildirimServisi bildirimServisi;
    private readonly IKayitServisi kayitServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi,
                           IKayitServisi kayitServisi)
    {
        cihazlar = new List<Cihaz>();
        this.bildirimServisi = bildirimServisi;
        this.kayitServisi = kayitServisi;
    }

    public IReadOnlyList<Cihaz> Cihazlar
    {
        get { return cihazlar.AsReadOnly(); }
    }

    private void IslemBildir(string mesaj)
    {
        bildirimServisi.BildirimGonder(mesaj);
        kayitServisi.Kaydet(mesaj);
    }

    public Cihaz? CihazBul(int kimlik)
    {
        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz.Kimlik == kimlik)
            {
                return cihaz;
            }
        }

        return null;
    }

    public bool CihazEkle(Cihaz cihaz)
    {
        if (CihazBul(cihaz.Kimlik) != null)
        {
            Console.WriteLine("Bu kimlik zaten mevcut!");
            return false;
        }

        cihazlar.Add(cihaz);
        IslemBildir(cihaz.Ad + " eklendi.");
        return true;
    }

    // baslangic cihazlari dosyaya kaydedilmez
    public void BaslangicCihaziEkle(Cihaz cihaz)
    {
        if (CihazBul(cihaz.Kimlik) != null)
        {
            return;
        }

        cihazlar.Add(cihaz);
        bildirimServisi.BildirimGonder(cihaz.Ad + " eklendi.");
    }

    public IAyarlanabilir? AyarlanacakCihaziGetir(int kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);

        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadi!");
            return null;
        }

        if (!(cihaz is IAyarlanabilir ayarlanabilir))
        {
            Console.WriteLine("Bu cihaz ayarlanabilir degildir!");
            return null;
        }

        if (!cihaz.AcikMi)
        {
            Console.WriteLine("Kapali cihaz ayarlanamaz!");
            return null;
        }

        return ayarlanabilir;
    }

    public void CihazlariListele()
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Kayitli cihaz yok.");
            return;
        }

        foreach (Cihaz cihaz in cihazlar)
        {
            cihaz.BilgileriGoster();
            Console.WriteLine("----------------");
        }
    }

    public bool CihazAc(int kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);

        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadi!");
            return false;
        }

        if (cihaz.AcikMi)
        {
            Console.WriteLine(cihaz.Ad + " zaten acik.");
            return false;
        }

        cihaz.Ac();
        IslemBildir(cihaz.Ad + " acildi.");
        return true;
    }

    public bool CihazKapat(int kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);

        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadi!");
            return false;
        }

        if (!cihaz.AcikMi)
        {
            Console.WriteLine(cihaz.Ad + " zaten kapali.");
            return false;
        }

        cihaz.Kapat();
        IslemBildir(cihaz.Ad + " kapatildi.");
        return true;
    }

    public bool CihazAyarla(int kimlik, int deger)
    {
        IAyarlanabilir? ayarlanabilir = AyarlanacakCihaziGetir(kimlik);

        if (ayarlanabilir == null)
        {
            return false;
        }

        Cihaz cihaz = (Cihaz)ayarlanabilir;

        if (!ayarlanabilir.Ayarla(deger))
        {
            Console.WriteLine("Gecersiz ayar degeri! Onceki deger korundu.");
            return false;
        }

        IslemBildir(cihaz.Ad + " " + ayarlanabilir.AyarDurumu
            + " olarak ayarlandi.");
        return true;
    }

    public void SenaryoCalistir(ISenaryo senaryo)
    {
        Console.WriteLine("\n>> " + senaryo.Ad + " calistiriliyor...");
        senaryo.Calistir(this);
        IslemBildir(senaryo.Ad + " senaryosu calistirildi.");
    }

    public void IslemGecmisiniGoster()
    {
        List<string> kayitlar = kayitServisi.GecmisiOku();

        if (kayitlar.Count == 0)
        {
            Console.WriteLine("Henuz kayit bulunmamaktadir.");
            return;
        }

        Console.WriteLine("\n--- ISLEM GECMISI ---");

        foreach (string kayit in kayitlar)
        {
            Console.WriteLine(kayit);
        }
    }
}

class EvdenCikisSenaryosu : ISenaryo
{
    public string Ad
    {
        get { return "Evden Cikis"; }
    }

    public void Calistir(CihazYoneticisi yonetici)
    {
        foreach (Cihaz cihaz in yonetici.Cihazlar)
        {
            if (cihaz is Lamba || cihaz is Klima)
            {
                if (cihaz.AcikMi)
                {
                    yonetici.CihazKapat(cihaz.Kimlik);
                }
            }
            else if (cihaz is GuvenlikSistemi)
            {
                if (!cihaz.AcikMi)
                {
                    yonetici.CihazAc(cihaz.Kimlik);
                }
            }
        }
    }
}

class GeceSenaryosu : ISenaryo
{
    private const int UykuSicakligi = 22;

    public string Ad
    {
        get { return "Gece"; }
    }

    // lambalar kapanir, klima 22 dereceye ayarlanir, guvenlik acilir
    public void Calistir(CihazYoneticisi yonetici)
    {
        foreach (Cihaz cihaz in yonetici.Cihazlar)
        {
            if (cihaz is Lamba)
            {
                if (cihaz.AcikMi)
                {
                    yonetici.CihazKapat(cihaz.Kimlik);
                }
            }
            else if (cihaz is Klima klima)
            {
                if (!klima.AcikMi)
                {
                    yonetici.CihazAc(klima.Kimlik);
                }

                if (klima.HedefSicaklik != UykuSicakligi)
                {
                    yonetici.CihazAyarla(klima.Kimlik, UykuSicakligi);
                }
            }
            else if (cihaz is GuvenlikSistemi)
            {
                if (!cihaz.AcikMi)
                {
                    yonetici.CihazAc(cihaz.Kimlik);
                }
            }
        }
    }
}

class Program
{
    static string SatirOku()
    {
        string? satir = Console.ReadLine();

        if (satir == null)
        {
            Console.WriteLine("\nGiris sonlandi, programdan cikiliyor...");
            Environment.Exit(0);
        }

        return satir;
    }

    static int? SayiOku(string mesaj)
    {
        Console.Write(mesaj);

        int sayi;

        if (!int.TryParse(SatirOku().Trim(), out sayi))
        {
            return null;
        }

        return sayi;
    }

    static void Main(string[] args)
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        IKayitServisi kayitServisi = new DosyaKayitServisi("islem_gecmisi.txt");

        CihazYoneticisi yonetici =
            new CihazYoneticisi(bildirimServisi, kayitServisi);

        yonetici.BaslangicCihaziEkle(new Lamba(1, "Salon Lambasi"));
        yonetici.BaslangicCihaziEkle(new Klima(2, "Klima"));
        yonetici.BaslangicCihaziEkle(new GuvenlikSistemi(3, "Guvenlik Sistemi"));

        List<ISenaryo> senaryolar = new List<ISenaryo>
        {
            new EvdenCikisSenaryosu(),
            new GeceSenaryosu()
        };

        while (true)
        {
            Console.WriteLine("\nAKILLI EV SIMULATORU");
            Console.WriteLine("1- Cihazlari listele");
            Console.WriteLine("2- Cihaz ekle");
            Console.WriteLine("3- Cihaz ac");
            Console.WriteLine("4- Cihaz kapat");
            Console.WriteLine("5- Cihaz ayarla");
            Console.WriteLine("6- Senaryo calistir");
            Console.WriteLine("7- Islem gecmisini goster");
            Console.WriteLine("0- Cikis");

            int? secim = SayiOku("Seciminiz: ");

            if (secim == null)
            {
                Console.WriteLine("Gecersiz secim! Lutfen sayi giriniz.");
                continue;
            }

            if (secim == 0)
            {
                Console.WriteLine("Programdan cikiliyor...");
                break;
            }
            else if (secim == 1)
            {
                yonetici.CihazlariListele();
            }
            else if (secim == 2)
            {
                int? kimlik = SayiOku("Cihaz kimligi: ");

                if (kimlik == null)
                {
                    Console.WriteLine("Gecersiz kimlik!");
                    continue;
                }

                if (yonetici.CihazBul(kimlik.Value) != null)
                {
                    Console.WriteLine("Bu kimlik zaten mevcut!");
                    continue;
                }

                Console.Write("Cihaz adi: ");
                string ad = SatirOku().Trim();

                if (ad == "")
                {
                    Console.WriteLine("Cihaz adi bos olamaz!");
                    continue;
                }

                Console.WriteLine("1- Lamba");
                Console.WriteLine("2- Klima");
                Console.WriteLine("3- Guvenlik Sistemi");

                int? tur = SayiOku("Cihaz turu: ");

                if (tur == 1)
                {
                    yonetici.CihazEkle(new Lamba(kimlik.Value, ad));
                }
                else if (tur == 2)
                {
                    yonetici.CihazEkle(new Klima(kimlik.Value, ad));
                }
                else if (tur == 3)
                {
                    yonetici.CihazEkle(new GuvenlikSistemi(kimlik.Value, ad));
                }
                else
                {
                    Console.WriteLine("Gecersiz cihaz turu!");
                }
            }
            else if (secim == 3 || secim == 4 || secim == 5)
            {
                int? kimlik = SayiOku("Cihaz kimligi: ");

                if (kimlik == null)
                {
                    Console.WriteLine("Gecersiz kimlik!");
                    continue;
                }

                if (secim == 3)
                {
                    yonetici.CihazAc(kimlik.Value);
                }
                else if (secim == 4)
                {
                    yonetici.CihazKapat(kimlik.Value);
                }
                else
                {
                    IAyarlanabilir? ayarlanabilir =
                        yonetici.AyarlanacakCihaziGetir(kimlik.Value);

                    if (ayarlanabilir == null)
                    {
                        continue;
                    }

                    int? deger = SayiOku(ayarlanabilir.AyarAciklamasi + ": ");

                    if (deger == null)
                    {
                        Console.WriteLine("Gecersiz deger! Lutfen sayi giriniz.");
                        continue;
                    }

                    yonetici.CihazAyarla(kimlik.Value, deger.Value);
                }
            }
            else if (secim == 6)
            {
                Console.WriteLine("\nMevcut senaryolar:");

                for (int i = 0; i < senaryolar.Count; i++)
                {
                    Console.WriteLine((i + 1) + "- " + senaryolar[i].Ad);
                }

                int? senaryoNo = SayiOku("Senaryo seciniz: ");

                if (senaryoNo == null
                    || senaryoNo < 1
                    || senaryoNo > senaryolar.Count)
                {
                    Console.WriteLine("Gecersiz senaryo secimi!");
                    continue;
                }

                yonetici.SenaryoCalistir(senaryolar[senaryoNo.Value - 1]);
            }
            else if (secim == 7)
            {
                yonetici.IslemGecmisiniGoster();
            }
            else
            {
                Console.WriteLine("Gecersiz secim!");
            }
        }
    }
}
