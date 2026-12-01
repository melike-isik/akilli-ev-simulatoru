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
        Console.WriteLine("Durum: " +
            (AcikMi ? "Acik" : "Kapali"));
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

cihazlar.Add(new Lamba(1, "Salon Lambasi"));
cihazlar.Add(new Klima(2, "Klima"));
cihazlar.Add(new GuvenlikSistemi(3, "Guvenlik Sistemi"));

Console.WriteLine("5- Cihaz ayarla");

else if (secim == 1)
{
    foreach (Cihaz cihaz in cihazlar)
    {
        cihaz.BilgileriGoster();
        Console.WriteLine("----------------");
    }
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
                    Console.Write("Parlaklik (1-100): ");
                }
                else if (cihaz is Klima)
                {
                    Console.Write("Sicaklik (16-30): ");
                }

                int deger;

                if (int.TryParse(Console.ReadLine(), out deger))
                {
                    ayarlanabilir.Ayarla(deger);
                }
                else
                {
                    Console.WriteLine("Gecersiz deger!");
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
