namespace Ornekler;

class Calisan
{
    public string Ad;

    public Calisan(string ad) => Ad = ad;

    public virtual void Tanit() => Console.WriteLine($"Adım {Ad}.");
}

class Ogretmen : Calisan
{
    public string Brans;

    // base(ad): "Adı üst sınıfın constructor'ı ayarlasın."
    public Ogretmen(string ad, string brans) : base(ad)
    {
        Brans = brans;
    }

    public override void Tanit()
    {
        base.Tanit(); // Önce üst sınıfın metodu çalışır.
        Console.WriteLine($"{Brans} öğretmeniyim."); // Sonra ek bilgi.
    }
}

static class BaseOrnegi
{
    public static void Goster()
    {
        Console.WriteLine("\n--- 5) base ---");

        new Ogretmen("Mehmet", "Fizik").Tanit();
    }
}

##########################


base olmadan:

class Calisan
{
    public string Ad; //Ahmet
    public DateTime GirisTarihi; // 2024-06-01
}

class Yazilimci : Calisan
{
    public string Dil;

    public Yazilimci(string ad, string dil)
    {
        Ad = ad;                       // çalışır
        GirisTarihi = DateTime.Now;
        Dil = dil;
    }
}

class Muhasebeci : Calisan
{
    public Muhasebeci(string ad)
    {
        Ad = ad;                       // GirisTarihi unutuldu, hata da vermez
    }
}