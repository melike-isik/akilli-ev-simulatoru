using System;
using System.Collections.Generic;

enum CihazTuru
{
    Lamba = 1,
    Klima = 2,
    Guvenlik = 3
}

interface IAyarlanabilir
{
    void Ayarla(int deger);
}

abstract class Cihaz
{
    public int Kimlik;
    public string Ad;
    public CihazTuru Tur;
    public bool AcikMi;

    public Cihaz(int kimlik, string ad, CihazTuru tur)
    {
        Kimlik = kimlik;
        Ad = ad;
        Tur = tur;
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
            Console.WriteLine("Durum: Acik");
        else
            Console.WriteLine("Durum: Kapali");
    }
}

class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklik { get; private set; }

    public Lamba(int kimlik, string ad)
        : base(kimlik, ad, CihazTuru.Lamba)
    {
        Parlaklik = 50;
    }

    public void Ayarla(int deger)
    {
        if (!AcikMi)
        {
            Console.WriteLine("Kapali lamba ayarlanamaz!");
        }
        else if (deger >= 1 && deger <= 100)
        {
            Parlaklik = deger;
            Console.WriteLine("Parlaklik ayarlandi.");
        }
        else
        {
            Console.WriteLine("Gecersiz parlaklik!");
        }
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
        : base(kimlik, ad, CihazTuru.Klima)
    {
        HedefSicaklik = 24;
    }

    public void Ayarla(int deger)
    {
        if (!AcikMi)
        {
            Console.WriteLine("Kapali klima ayarlanamaz!");
        }
        else if (deger >= 16 && deger <= 30)
        {
            HedefSicaklik = deger;
            Console.WriteLine("Sicaklik ayarlandi.");
        }
        else
        {
            Console.WriteLine("Gecersiz sicaklik!");
        }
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
        : base(kimlik, ad, CihazTuru.Guvenlik)
    {
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<Cihaz> cihazlar = new List<Cihaz>();

        cihazlar.Add(new Lamba(1, "Salon Lambasi"));
        cihazlar.Add(new Klima(2, "Klima"));
        cihazlar.Add(new GuvenlikSistemi(3, "Guvenlik Sistemi"));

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
                foreach (Cihaz cihaz in cihazlar)
                {
                    cihaz.BilgileriGoster();
                    Console.WriteLine("----------------");
                }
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

                bool varMi = false;

                foreach (Cihaz cihaz in cihazlar)
                {
                    if (cihaz.Kimlik == kimlik)
                    {
                        varMi = true;
                        break;
                    }
                }

                if (varMi)
                {
                    Console.WriteLine("Bu kimlik zaten mevcut!");
                    continue;
                }

                Console.Write("Cihaz adi: ");
                string ad = Console.ReadLine() ?? "";

                Console.WriteLine("1- Lamba");
                Console.WriteLine("2- Klima");
                Console.WriteLine("3- Guvenlik");

                Console.Write("Cihaz turu: ");
                int tur;

                if (!int.TryParse(Console.ReadLine(), out tur)
                    || tur < 1 || tur > 3)
                {
                    Console.WriteLine("Gecersiz cihaz turu!");
                    continue;
                }

                if (tur == 1)
                {
                    cihazlar.Add(new Lamba(kimlik, ad));
                }
                else if (tur == 2)
                {
                    cihazlar.Add(new Klima(kimlik, ad));
                }
                else
                {
                    cihazlar.Add(new GuvenlikSistemi(kimlik, ad));
                }

                Console.WriteLine("Cihaz eklendi.");
            }
            else if (secim == 3 || secim == 4)
            {
                Console.Write("Cihaz kimligi: ");
                int kimlik;

                if (!int.TryParse(Console.ReadLine(), out kimlik))
                {
                    Console.WriteLine("Gecersiz kimlik!");
                    continue;
                }

                bool bulundu = false;

                foreach (Cihaz cihaz in cihazlar)
                {
                    if (cihaz.Kimlik == kimlik)
                    {
                        bulundu = true;

                        if (secim == 3)
                        {
                            cihaz.Ac();
                            Console.WriteLine("Cihaz acildi.");
                        }
                        else
                        {
                            cihaz.Kapat();
                            Console.WriteLine("Cihaz kapatildi.");
                        }

                        break;
                    }
                }

                if (!bulundu)
                {
                    Console.WriteLine("Cihaz bulunamadi!");
                }
            }
            else if (secim == 5)
            {
                Console.Write("Cihaz kimligi: ");
                int kimlik;

                if (!int.TryParse(Console.ReadLine(), out kimlik))
                {
                    Console.WriteLine("Gecersiz kimlik!");
                    continue;
                }

                bool bulundu = false;

                foreach (Cihaz cihaz in cihazlar)
                {
                    if (cihaz.Kimlik == kimlik)
                    {
                        bulundu = true;

                        if (cihaz is IAyarlanabilir ayarlanabilir)
                        {
                            if (!cihaz.AcikMi)
                            {
                                Console.WriteLine(
                                    "Kapali cihaz ayarlanamaz!");
                                break;
                            }

                            if (cihaz is Lamba)
                            {
                                Console.Write(
                                    "Parlaklik (1-100): ");
                            }
                            else if (cihaz is Klima)
                            {
                                Console.Write(
                                    "Sicaklik (16-30): ");
                            }

                            int deger;

                            if (int.TryParse(Console.ReadLine(),
                                out deger))
                            {
                                ayarlanabilir.Ayarla(deger);
                            }
                            else
                            {
                                Console.WriteLine(
                                    "Gecersiz deger!");
                            }
                        }
                        else
                        {
                            Console.WriteLine(
                                "Bu cihaz ayarlanabilir degildir!");
                        }

                        break;
                    }
                }

                if (!bulundu)
                {
                    Console.WriteLine("Cihaz bulunamadi!");
                }
            }
            else
            {
                Console.WriteLine("Gecersiz secim!");
            }
        }
    }
}
