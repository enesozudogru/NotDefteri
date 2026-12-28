namespace Ornekler;

class Telefon
{
    public string Marka;
    public int Sarj;

    // Constructor: sınıfla aynı isimde, dönüş tipi yok, "new" yazınca çalışır.
    public Telefon(string marka)
    {
        Marka = marka;
        Sarj = 100; // Her yeni telefon dolu gelsin.
        Console.WriteLine($"{Marka} telefon oluşturuldu.");
    }
}

static class ConstructorOrnegi
{
    public static void Goster()
    {
        Console.WriteLine("\n--- 4) Constructor (Yapıcı Metot) ---");

        var telefon = new Telefon("Nokia"); // Constructor burada çalışır.
        Console.WriteLine($"Şarj: %{telefon.Sarj}");
    }
}
