namespace Ornekler;

// Kalıtım: Ogrenci, Kisi'de olan her şeyi hazır alır.
class Kisi
{
    public string Ad = "";
    public string KimlikNo = "";
    public void Selamla() => Console.WriteLine($"Merhaba, ben {Ad}.");
}

class Ogrenci : Kisi // ":" işareti "miras al" demek
{
    public void DersCalis() => Console.WriteLine($"{Ad} ders çalışıyor.");
}

static class KalitimOrnegi
{
    public static void Goster()
    {
        Console.WriteLine("\n--- 2) Inheritance (Kalıtım) ---");

        var ogrenci = new Ogrenci();
        ogrenci.Ad = "Ayşe";  // Kisi'den geldi
        ogrenci.KimlikNo = "123456789";
        ogrenci.Selamla();    // Kisi'den geldi
        ogrenci.DersCalis();  // Ogrenci'nin kendisinden
    }
}
