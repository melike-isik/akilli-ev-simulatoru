using System;
using System.Collections.Generic;

interface IAyarlanabilir
{
    bool Ayarla(int deger);
}

interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}

class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine("Bildirim: " + mesaj);
    }
}

abstract class Cihaz
{
    public int Kimlik;
    public string Ad;
    public bool AcikMi;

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
        Console.WriteLine("Tur: " + GetType().Name);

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
        Console.WriteLine("Hedef sicaklik: "
            + HedefSicaklik + " C");
    }
}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(int kimlik, string ad)
        : base(kimlik, ad)
    {
    }
}

class CihazYoneticisi
{
    private readonly List<Cihaz> cihazlar;
    private readonly IBildirimServisi bildirimServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        cihazlar = new List<Cihaz>();
        this.bildirimServisi = bildirimServisi;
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

    public void CihazEkle(Cihaz cihaz)
    {
        if (CihazBul(cihaz.Kimlik) != null)
        {
            Console.WriteLine("Bu kimlik zaten mevcut!");
            return;
        }

        cihazlar.Add(cihaz);

        bildirimServisi.BildirimGonder(
            cihaz.Ad + " eklendi.");
    }

    public void CihazlariListele()
    {
        foreach (Cihaz cihaz in cihazlar)
        {
            cihaz.BilgileriGoster();
            Console.WriteLine("----------------");
        }
    }

    public void CihazAc(int kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);

        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadi!");
            return;
        }

        cihaz.Ac();

        bildirimServisi.BildirimGonder(
            cihaz.Ad + " acildi.");
    }

    public void CihazKapat(int kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);

        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadi!");
            return;
        }

        cihaz.Kapat();

        bildirimServisi.BildirimGonder(
            cihaz.Ad + " kapatildi.");
    }

    public void CihazAyarla(int kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);

        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadi!");
            return;
        }

        if (!(cihaz is IAyarlanabilir ayarlanabilir))
        {
            Console.WriteLine(
                "Bu cihaz ayarlanabilir degildir!");
            return;
        }

        if (!cihaz.AcikMi)
        {
            Console.WriteLine(
                "Kapali cihaz ayarlanamaz!");
            return;
        }

        if (cihaz is Lamba)
        {
            Console.Write("Parlaklik (1-100): ");
        }
        else if (cihaz is Klima)
        {
            Console.Write("Sicaklik (16-30): ");
        }

        int deger;

        if (!int.TryParse(Console.ReadLine(), out deger))
        {
            Console.WriteLine("Gecersiz deger!");
            return;
        }

        if (!ayarlanabilir.Ayarla(deger))
        {
            Console.WriteLine("Gecersiz ayar degeri!");
            return;
        }

        if (cihaz is Lamba)
        {
            bildirimServisi.BildirimGonder(
                cihaz.Ad + " parlakligi %"
                + deger + " olarak ayarlandi.");
        }
        else if (cihaz is Klima)
        {
            bildirimServisi.BildirimGonder(
                cihaz.Ad + " " + deger
                + " dereceye ayarlandi.");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        IBildirimServisi bildirimServisi =
            new KonsolBildirimServisi();

        CihazYoneticisi yonetici =
            new CihazYoneticisi(bildirimServisi);

        yonetici.CihazEkle(
            new Lamba(1, "Salon Lambasi"));

        yonetici.CihazEkle(
            new Klima(2, "Klima"));

        yonetici.CihazEkle(
            new GuvenlikSistemi(3, "Guvenlik Sistemi"));

        while (true)
        {
            Console.WriteLine("\nAKILLI EV SIMULATORU");
            Console.WriteLine("1- Cihazlari listele");
            Console.WriteLine("2- Yeni cihaz ekle");
            Console.WriteLine("3- Cihaz ac");
            Console.WriteLine("4- Cihaz kapat");
            Console.WriteLine("5- Cihaz ayarla");
            Console.WriteLine("0- Cikis");

            Console.Write("Seciminiz: ");

            int secim;

            if (!int.TryParse(Console.ReadLine(), out secim))
            {
                Console.WriteLine("Gecersiz secim!");
                continue;
            }

            if (secim == 0)
            {
                break;
            }
            else if (secim == 1)
            {
                yonetici.CihazlariListele();
            }
            else if (secim == 2)
            {
                Console.Write("Cihaz kimligi: ");

                int kimlik;

                if (!int.TryParse(Console.ReadLine(), out kimlik))
                {
                    Console.WriteLine("Gecersiz kimlik!");
                    continue;
                }

                Console.Write("Cihaz adi: ");
                string ad = Console.ReadLine() ?? "";

                Console.WriteLine("1- Lamba");
                Console.WriteLine("2- Klima");
                Console.WriteLine("3- Guvenlik");

                Console.Write("Cihaz turu: ");

                int tur;

                if (!int.TryParse(Console.ReadLine(), out tur))
                {
                    Console.WriteLine("Gecersiz cihaz turu!");
                    continue;
                }

                if (tur == 1)
                {
                    yonetici.CihazEkle(
                        new Lamba(kimlik, ad));
                }
                else if (tur == 2)
                {
                    yonetici.CihazEkle(
                        new Klima(kimlik, ad));
                }
                else if (tur == 3)
                {
                    yonetici.CihazEkle(
                        new GuvenlikSistemi(kimlik, ad));
                }
                else
                {
                    Console.WriteLine("Gecersiz cihaz turu!");
                }
            }
            else if (secim == 3 || secim == 4 || secim == 5)
            {
                Console.Write("Cihaz kimligi: ");

                int kimlik;

                if (!int.TryParse(Console.ReadLine(), out kimlik))
                {
                    Console.WriteLine("Gecersiz kimlik!");
                    continue;
                }

                if (secim == 3)
                {
                    yonetici.CihazAc(kimlik);
                }
                else if (secim == 4)
                {
                    yonetici.CihazKapat(kimlik);
                }
                else
                {
                    yonetici.CihazAyarla(kimlik);
                }
            }
            else
            {
                Console.WriteLine("Gecersiz secim!");
            }
        }
    }
}
